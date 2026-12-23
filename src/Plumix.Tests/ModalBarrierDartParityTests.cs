using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/modal_barrier_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ModalBarrierDartParityTests
{
    private static readonly Color KTestRed = new Color(0xFFFF0000);

    private bool _tapped;

    private bool _hovered;

    private Widget _tapTarget = null!;

    private Widget _hoverTarget = null!;

    private Animation<Color?> _colorAnimation = null!;

    private void SetUp()
    {
        _tapped = false;
        _colorAnimation = new AlwaysStoppedAnimation<Color?>(KTestRed);
        _tapTarget = new GestureDetector(
            onTap: () => _tapped = true,
            child: SizedBox.Square(dimension: 10.0, child: new Text("target", textDirection: TextDirection.Ltr)));

        _hovered = false;
        _hoverTarget = new MouseRegion(
            onHover: _ => _hovered = true,
            onEnter: _ => _hovered = true,
            onExit: _ => _hovered = true,
            child: SizedBox.Square(dimension: 10.0, child: new Text("target", textDirection: TextDirection.Ltr)));
    }

    [Fact(DisplayName = "ModalBarrier prevents interactions with widgets behind it")]
    public void PreventsInteractionsWithWidgetsBehindIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Widget subject = new Stack(
            textDirection: TextDirection.Ltr,
            children: [_tapTarget, new ModalBarrier(dismissible: false)]);

        tester.PumpWidget(subject);
        tester.Tap(Find.Text("target"));
        tester.PumpWidget(subject);
        Assert.False(_tapped, "because the tap is not prevented by ModalBarrier");
    }

    [Fact(DisplayName = "ModalBarrier prevents hover interactions with widgets behind it")]
    public void PreventsHoverInteractionsWithWidgetsBehindIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Widget subject = new Stack(
            textDirection: TextDirection.Ltr,
            children: [_hoverTarget, new ModalBarrier(dismissible: false)]);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        // Start out of hoverTarget
        gesture.MoveTo(new Offset(100.0, 100.0));

        tester.PumpWidget(subject);
        // Move into hoverTarget and tap
        gesture.Down(new Offset(5.0, 5.0));
        tester.PumpWidget(subject);
        gesture.Up();
        tester.PumpWidget(subject);

        // Move out
        gesture.MoveTo(new Offset(100.0, 100.0));
        tester.PumpWidget(subject);

        Assert.False(_hovered, "because the hover is not prevented by ModalBarrier");
    }

    [Fact(DisplayName = "ModalBarrier does not prevent interactions with widgets in front of it")]
    public void DoesNotPreventInteractionsWithWidgetsInFrontOfIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Widget subject = new Stack(
            textDirection: TextDirection.Ltr,
            children: [new ModalBarrier(dismissible: false), _tapTarget]);

        tester.PumpWidget(subject);
        tester.Tap(Find.Text("target"));
        tester.PumpWidget(subject);
        Assert.True(_tapped, "because the tap is prevented by ModalBarrier");
    }

    [Fact(DisplayName = "ModalBarrier does not prevent interactions with translucent widgets in front of it")]
    public void DoesNotPreventInteractionsWithTranslucentWidgetsInFrontOfIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool dragged = false;
        Widget subject = new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new ModalBarrier(dismissible: false),
                new GestureDetector(
                    behavior: HitTestBehavior.Translucent,
                    onHorizontalDragStart: _ => dragged = true,
                    child: new Center(child: new Text("target", textDirection: TextDirection.Ltr))),
            ]);

        tester.PumpWidget(subject);
        tester.DragFrom(
            tester.GetBottomRight(Find.ByType<GestureDetector>()) - new Offset(10.0, 10.0),
            new Offset(-20.0, 0.0));
        tester.PumpWidget(subject);
        Assert.True(dragged, "because the drag is prevented by ModalBarrier");
    }

    [Fact(DisplayName = "ModalBarrier does not prevent hover interactions with widgets in front of it")]
    public void DoesNotPreventHoverInteractionsWithWidgetsInFrontOfIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Widget subject = new Stack(
            textDirection: TextDirection.Ltr,
            children: [new ModalBarrier(dismissible: false), _hoverTarget]);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        // Start out of hoverTarget
        gesture.MoveTo(new Offset(100.0, 100.0));
        tester.PumpWidget(subject);
        Assert.False(_hovered);

        // Move into hoverTarget
        gesture.MoveTo(new Offset(5.0, 5.0));
        tester.PumpWidget(subject);
        Assert.True(_hovered, "because the hover is prevented by ModalBarrier");
        _hovered = false;

        // Move out
        gesture.MoveTo(new Offset(100.0, 100.0));
        tester.PumpWidget(subject);
        Assert.True(_hovered, "because the hover is prevented by ModalBarrier");
        _hovered = false;
    }

    [Fact(DisplayName = "ModalBarrier plays system alert sound when user tries to dismiss it")]
    public void PlaysSystemAlertSoundWhenUserTriesToDismissIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        List<string> playedSystemSounds = [];
        try
        {
            SystemChannels.Platform.SetPlatformMethodCallHandler((MethodCall methodCall) =>
            {
                if (methodCall.Method == "SystemSound.play")
                {
                    playedSystemSounds.Add((string)methodCall.Arguments!);
                }
                return Task.FromResult<object?>(null);
            });

            Widget subject = new Stack(
                textDirection: TextDirection.Ltr,
                children: [_tapTarget, new ModalBarrier(dismissible: false)]);

            tester.PumpWidget(subject);
            tester.Tap(Find.Text("target"));
            tester.PumpWidget(subject);
        }
        finally
        {
            SystemChannels.Platform.SetPlatformMethodCallHandler(null);
        }
        Assert.Equal(1, playedSystemSounds.Count);
        Assert.Equal(SystemSound.DartName(SystemSoundType.Alert), playedSystemSounds[0]);
    }

    [Fact(DisplayName = "ModalBarrier pops the Navigator when dismissed by primary tap")]
    public void PopsTheNavigatorWhenDismissedByPrimaryTap()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new SecondWidget(),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        // Press the barrier; it shouldn't dismiss yet
        TestGesture gesture = tester.Press(Find.ByKey(new ValueKey<string>("barrier")));
        tester.PumpAndSettle();
        // begin transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));

        // Release the pointer; the barrier should be dismissed
        gesture.Up();
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        // end transition
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));
    }

    [Fact(DisplayName = "ModalBarrier pops the Navigator when dismissed by non-primary tap")]
    public void PopsTheNavigatorWhenDismissedByNonPrimaryTap()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new SecondWidget(),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        // Press the barrier; it shouldn't dismiss yet
        TestGesture gesture = tester.Press(
            Find.ByKey(new ValueKey<string>("barrier")),
            buttons: PointerButtons.Secondary);
        tester.PumpAndSettle();
        // begin transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));

        // Release the pointer; the barrier should be dismissed
        gesture.Up();
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        // end transition
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));
    }

    [Fact(DisplayName = "ModalBarrier may pop the Navigator when competing with other gestures")]
    public void MayPopTheNavigatorWhenCompetingWithOtherGestures()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new SecondWidgetWithCompetence(),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        // Tap on the barrier to dismiss it
        tester.Tap(Find.ByKey(new ValueKey<string>("barrier")));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));
    }

    [Fact(DisplayName = "ModalBarrier does not pop the Navigator with a WillPopScope that returns false")]
    public void DoesNotPopTheNavigatorWithAWillPopScopeThatReturnsFalse()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool willPopCalled = false;
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new Stack(
                children:
                [
                    new SecondWidget(),
                    new WillPopScope(
                        child: new SizedBox(),
                        onWillPop: () =>
                        {
                            willPopCalled = true;
                            return Task.FromResult(false);
                        }),
                ]),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Assert.False(willPopCalled);

        // Tap on the barrier to attempt to dismiss it
        tester.Tap(Find.ByKey(new ValueKey<string>("barrier")));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));

        Assert.True(willPopCalled);
    }

    [Fact(DisplayName = "ModalBarrier pops the Navigator with a WillPopScope that returns true")]
    public void PopsTheNavigatorWithAWillPopScopeThatReturnsTrue()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool willPopCalled = false;
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new Stack(
                children:
                [
                    new SecondWidget(),
                    new WillPopScope(
                        child: new SizedBox(),
                        onWillPop: () =>
                        {
                            willPopCalled = true;
                            return Task.FromResult(true);
                        }),
                ]),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Assert.False(willPopCalled);

        // Tap on the barrier to attempt to dismiss it
        tester.Tap(Find.ByKey(new ValueKey<string>("barrier")));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        Assert.True(willPopCalled);
    }

    [Fact(DisplayName = "ModalBarrier will call onDismiss callback")]
    public void WillCallOnDismissCallback()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool dismissCallbackCalled = false;
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new SecondWidget(onDismiss: () => dismissCallbackCalled = true),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));
        Assert.False(dismissCallbackCalled);

        // Tap on the barrier
        tester.Tap(Find.ByKey(new ValueKey<string>("barrier")));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        // end transition
        Assert.True(dismissCallbackCalled);
    }

    [DebugOnlyFact(DisplayName = "ModalBarrier when onDismiss throws, should have correct context")]
    public void WhenOnDismissThrowsShouldHaveCorrectContext()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        FlutterExceptionHandler? handler = FlutterError.OnError;
        FlutterErrorDetails? error = null;
        FlutterError.OnError = details => error = details;

        var barrierKey = new UniqueKey();
        tester.PumpWidget(new TestWidgetsApp(home: new ModalBarrier(
            key: barrierKey,
            onDismiss: () => throw new Exception("deliberate"))));
        tester.Tap(Find.ByKey(barrierKey));
        tester.Pump();

        Assert.Contains("handling a gesture", error?.Context?.ToString());
        FlutterError.OnError = handler;
    }

    [Fact(DisplayName = "ModalBarrier will not pop when given an onDismiss callback")]
    public void WillNotPopWhenGivenAnOnDismissCallback()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new SecondWidget(onDismiss: () => { }),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));

        // Tap on the barrier
        tester.Tap(Find.ByKey(new ValueKey<string>("barrier")));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        // end transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));
    }

    [Fact(DisplayName = "ModalBarrier Undismissible ModalBarrier hidden in semantic tree")]
    public void UndismissibleModalBarrierHiddenInSemanticTree()
    {
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        SetUp();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new ModalBarrier(dismissible: false));

        var expectedSemantics = TestSemantics.Root();
        semantics.ExpectHasSemantics(expectedSemantics);

        semantics.Dispose();
    }

    [Theory(DisplayName =
        "ModalBarrier Dismissible ModalBarrier includes button in semantic tree on iOS, macOS and android")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Android)]
    public void DismissibleModalBarrierIncludesButtonInSemanticTreeOnIOSMacOSAndAndroid(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        SetUp();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ModalBarrier(semanticsLabel: "Dismiss")));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    rect: TestSemantics.FullScreen,
                    actions: SemanticsActions.Tap | SemanticsActions.Dismiss,
                    label: "Dismiss",
                    textDirection: TextDirection.Ltr),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "ModalBarrier ModalBarrier does not crash at zero area")]
    public void ModalBarrierDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new ModalBarrier()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ModalBarrier>()));
    }

    [Fact(DisplayName = "AnimatedModalBarrier prevents interactions with widgets behind it")]
    public void AnimatedModalBarrierPreventsInteractionsWithWidgetsBehindIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Widget subject = new Stack(
            textDirection: TextDirection.Ltr,
            children: [_tapTarget, new AnimatedModalBarrier(dismissible: false, color: _colorAnimation)]);

        tester.PumpWidget(subject);
        tester.Tap(Find.Text("target"));
        tester.PumpWidget(subject);
        Assert.False(_tapped, "because the tap is not prevented by ModalBarrier");
    }

    [Fact(DisplayName = "AnimatedModalBarrier prevents hover interactions with widgets behind it")]
    public void AnimatedModalBarrierPreventsHoverInteractionsWithWidgetsBehindIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Widget subject = new Stack(
            textDirection: TextDirection.Ltr,
            children: [_hoverTarget, new AnimatedModalBarrier(dismissible: false, color: _colorAnimation)]);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        // Start out of hoverTarget
        gesture.MoveTo(new Offset(100.0, 100.0));

        tester.PumpWidget(subject);
        // Move into hoverTarget and tap
        gesture.Down(new Offset(5.0, 5.0));
        tester.PumpWidget(subject);
        gesture.Up();
        tester.PumpWidget(subject);

        // Move out
        gesture.MoveTo(new Offset(100.0, 100.0));
        tester.PumpWidget(subject);

        Assert.False(_hovered, "because the hover is not prevented by AnimatedModalBarrier");
    }

    [Fact(DisplayName = "AnimatedModalBarrier does not prevent interactions with widgets in front of it")]
    public void AnimatedModalBarrierDoesNotPreventInteractionsWithWidgetsInFrontOfIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Widget subject = new Stack(
            textDirection: TextDirection.Ltr,
            children: [new AnimatedModalBarrier(dismissible: false, color: _colorAnimation), _tapTarget]);

        tester.PumpWidget(subject);
        tester.Tap(Find.Text("target"));
        tester.PumpWidget(subject);
        Assert.True(_tapped, "because the tap is prevented by AnimatedModalBarrier");
    }

    [Fact(DisplayName = "AnimatedModalBarrier does not prevent interactions with translucent widgets in front of it")]
    public void AnimatedModalBarrierDoesNotPreventInteractionsWithTranslucentWidgetsInFrontOfIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool dragged = false;
        Widget subject = new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new AnimatedModalBarrier(dismissible: false, color: _colorAnimation),
                new GestureDetector(
                    behavior: HitTestBehavior.Translucent,
                    onHorizontalDragStart: _ => dragged = true,
                    child: new Center(child: new Text("target", textDirection: TextDirection.Ltr))),
            ]);

        tester.PumpWidget(subject);
        tester.DragFrom(
            tester.GetBottomRight(Find.ByType<GestureDetector>()) - new Offset(10.0, 10.0),
            new Offset(-20.0, 0.0));
        tester.PumpWidget(subject);
        Assert.True(dragged, "because the drag is prevented by AnimatedModalBarrier");
    }

    [Fact(DisplayName = "AnimatedModalBarrier does not prevent hover interactions with widgets in front of it")]
    public void AnimatedModalBarrierDoesNotPreventHoverInteractionsWithWidgetsInFrontOfIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Widget subject = new Stack(
            textDirection: TextDirection.Ltr,
            children: [new AnimatedModalBarrier(dismissible: false, color: _colorAnimation), _hoverTarget]);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        // Start out of hoverTarget
        gesture.MoveTo(new Offset(100.0, 100.0));
        tester.PumpWidget(subject);
        Assert.False(_hovered);

        // Move into hoverTarget
        gesture.MoveTo(new Offset(5.0, 5.0));
        tester.PumpWidget(subject);
        Assert.True(_hovered, "because the hover is prevented by AnimatedModalBarrier");
        _hovered = false;

        // Move out
        gesture.MoveTo(new Offset(100.0, 100.0));
        tester.PumpWidget(subject);
        Assert.True(_hovered, "because the hover is prevented by AnimatedModalBarrier");
        _hovered = false;
    }

    [Fact(DisplayName = "AnimatedModalBarrier plays system alert sound when user tries to dismiss it")]
    public void AnimatedModalBarrierPlaysSystemAlertSoundWhenUserTriesToDismissIt()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        List<string> playedSystemSounds = [];
        try
        {
            SystemChannels.Platform.SetPlatformMethodCallHandler((MethodCall methodCall) =>
            {
                if (methodCall.Method == "SystemSound.play")
                {
                    playedSystemSounds.Add((string)methodCall.Arguments!);
                }
                return Task.FromResult<object?>(null);
            });

            Widget subject = new Stack(
                textDirection: TextDirection.Ltr,
                children: [_tapTarget, new AnimatedModalBarrier(dismissible: false, color: _colorAnimation)]);

            tester.PumpWidget(subject);
            tester.Tap(Find.Text("target"));
            tester.PumpWidget(subject);
        }
        finally
        {
            SystemChannels.Platform.SetPlatformMethodCallHandler(null);
        }
        Assert.Equal(1, playedSystemSounds.Count);
        Assert.Equal(SystemSound.DartName(SystemSoundType.Alert), playedSystemSounds[0]);
    }

    [Fact(DisplayName = "AnimatedModalBarrier pops the Navigator when dismissed by primary tap")]
    public void AnimatedModalBarrierPopsTheNavigatorWhenDismissedByPrimaryTap()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new AnimatedSecondWidget(),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        // Press the barrier; it shouldn't dismiss yet
        TestGesture gesture = tester.Press(Find.ByKey(new ValueKey<string>("barrier")));
        tester.PumpAndSettle();
        // begin transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));

        // Release the pointer; the barrier should be dismissed
        gesture.Up();
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        // end transition
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));
    }

    [Fact(DisplayName = "AnimatedModalBarrier pops the Navigator when dismissed by non-primary tap")]
    public void AnimatedModalBarrierPopsTheNavigatorWhenDismissedByNonPrimaryTap()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new AnimatedSecondWidget(),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        // Press the barrier; it shouldn't dismiss yet
        TestGesture gesture = tester.Press(
            Find.ByKey(new ValueKey<string>("barrier")),
            buttons: PointerButtons.Secondary);
        tester.PumpAndSettle();
        // begin transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));

        // Release the pointer; the barrier should be dismissed
        gesture.Up();
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        // end transition
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));
    }

    [Fact(DisplayName = "AnimatedModalBarrier may pop the Navigator when competing with other gestures")]
    public void AnimatedModalBarrierMayPopTheNavigatorWhenCompetingWithOtherGestures()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new AnimatedSecondWidgetWithCompetence(),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        // Tap on the barrier to dismiss it
        tester.Tap(Find.ByKey(new ValueKey<string>("barrier")));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));
    }

    [Fact(DisplayName = "AnimatedModalBarrier does not pop the Navigator with a WillPopScope that returns false")]
    public void AnimatedModalBarrierDoesNotPopTheNavigatorWithAWillPopScopeThatReturnsFalse()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool willPopCalled = false;
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new Stack(
                children:
                [
                    new AnimatedSecondWidget(),
                    new WillPopScope(
                        child: new SizedBox(),
                        onWillPop: () =>
                        {
                            willPopCalled = true;
                            return Task.FromResult(false);
                        }),
                ]),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Assert.False(willPopCalled);

        // Tap on the barrier to attempt to dismiss it
        tester.Tap(Find.ByKey(new ValueKey<string>("barrier")));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));

        Assert.True(willPopCalled);
    }

    [Fact(DisplayName = "AnimatedModalBarrier pops the Navigator with a WillPopScope that returns true")]
    public void AnimatedModalBarrierPopsTheNavigatorWithAWillPopScopeThatReturnsTrue()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool willPopCalled = false;
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new Stack(
                children:
                [
                    new AnimatedSecondWidget(),
                    new WillPopScope(
                        child: new SizedBox(),
                        onWillPop: () =>
                        {
                            willPopCalled = true;
                            return Task.FromResult(true);
                        }),
                ]),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Assert.False(willPopCalled);

        // Tap on the barrier to attempt to dismiss it
        tester.Tap(Find.ByKey(new ValueKey<string>("barrier")));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        Assert.True(willPopCalled);
    }

    [Fact(DisplayName = "AnimatedModalBarrier will call onDismiss callback")]
    public void AnimatedModalBarrierWillCallOnDismissCallback()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        bool dismissCallbackCalled = false;
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new AnimatedSecondWidget(
                onDismiss: () => dismissCallbackCalled = true),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));
        Assert.False(dismissCallbackCalled);

        // Tap on the barrier
        tester.Tap(Find.ByKey(new ValueKey<string>("barrier")));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        // end transition
        Assert.True(dismissCallbackCalled);
    }

    [Fact(DisplayName = "AnimatedModalBarrier will not pop when given an onDismiss callback")]
    public void AnimatedModalBarrierWillNotPopWhenGivenAnOnDismissCallback()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        Dictionary<string, WidgetBuilder> routes = new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new FirstWidget(),
            ["/modal"] = (BuildContext context) => new AnimatedSecondWidget(onDismiss: () => { }),
        };

        tester.PumpWidget(new TestWidgetsApp(routes: routes));

        // Initially the barrier is not visible
        Finds.Nothing(Find.ByKey(new ValueKey<string>("barrier")));

        // Tapping on X routes to the barrier
        tester.Tap(Find.Text("X"));
        tester.Pump();
        // begin transition
        tester.Pump(TimeSpan.FromSeconds(1));
        // end transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));

        // Tap on the barrier
        tester.Tap(Find.ByKey(new ValueKey<string>("barrier")));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        // end transition
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("barrier")));
    }

    [Fact(DisplayName = "AnimatedModalBarrier Undismissible AnimatedModalBarrier hidden in semantic tree")]
    public void UndismissibleAnimatedModalBarrierHiddenInSemanticTree()
    {
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        SetUp();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new AnimatedModalBarrier(dismissible: false, color: _colorAnimation));

        var expectedSemantics = TestSemantics.Root();
        semantics.ExpectHasSemantics(expectedSemantics);

        semantics.Dispose();
    }

    [Theory(DisplayName =
        "AnimatedModalBarrier Dismissible AnimatedModalBarrier includes button in semantic tree on iOS, "
        + "macOS and android")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Android)]
    public void DismissibleAnimatedModalBarrierIncludesButtonInSemanticTreeOnIOSMacOSAndAndroid(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        SetUp();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedModalBarrier(semanticsLabel: "Dismiss", color: _colorAnimation)));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    rect: TestSemantics.FullScreen,
                    actions: SemanticsActions.Tap | SemanticsActions.Dismiss,
                    label: "Dismiss",
                    textDirection: TextDirection.Ltr),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "AnimatedModalBarrier AnimatedModalBarrier does not crash at zero area")]
    public void AnimatedModalBarrierDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new AnimatedModalBarrier(color: _colorAnimation)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<AnimatedModalBarrier>()));
    }

    [Theory(DisplayName = "SemanticsClipper SemanticsClipper correctly clips Semantics.rect in four directions")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Android)]
    public void SemanticsClipperCorrectlyClipsSemanticsRectInFourDirections(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester(devicePixelRatio: 3.0);
        SetUp();
        var semantics = new SemanticsTester(tester);
        var notifier = new ValueNotifier<EdgeInsets>(EdgeInsets.FromLTRB(10.0, 20.0, 30.0, 40.0));
        tester.AddTearDown(notifier.Dispose);
        Rect fullScreen = TestSemantics.FullScreen;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ModalBarrier(semanticsLabel: "Dismiss", clipDetailsNotifier: notifier)));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    rect: Rect.FromLTRB(
                        fullScreen.Left + 10.0,
                        fullScreen.Top + 20.0,
                        fullScreen.Right - 30.0,
                        fullScreen.Bottom - 40.0),
                    actions: SemanticsActions.Tap | SemanticsActions.Dismiss,
                    label: "Dismiss",
                    textDirection: TextDirection.Ltr),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "uses default mouse cursor")]
    public void UsesDefaultMouseCursor()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children: [new MouseRegion(cursor: SystemMouseCursors.Click), new ModalBarrier(dismissible: false)]));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse, pointer: 1);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<ModalBarrier>()));

        tester.Pump();

        Assert.Equal(SystemMouseCursors.Basic, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    private sealed class FirstWidget : StatelessWidget
    {
        public FirstWidget(Key? key = null) : base(key: key)
        {
        }

        public override Widget Build(BuildContext context)
        {
            return new GestureDetector(onTap: () => Navigator.PushNamed(context, "/modal"), child: new Text("X"));
        }
    }

    private sealed class SecondWidget : StatelessWidget
    {
        public Action? OnDismiss { get; }

        public SecondWidget(Key? key = null, Action? onDismiss = null) : base(key: key)
        {
            OnDismiss = onDismiss;
        }

        public override Widget Build(BuildContext context)
        {
            return new ModalBarrier(key: new ValueKey<string>("barrier"), onDismiss: OnDismiss);
        }
    }

    private sealed class AnimatedSecondWidget : StatelessWidget
    {
        public Action? OnDismiss { get; }

        public AnimatedSecondWidget(Key? key = null, Action? onDismiss = null) : base(key: key)
        {
            OnDismiss = onDismiss;
        }

        public override Widget Build(BuildContext context)
        {
            return new AnimatedModalBarrier(
                key: new ValueKey<string>("barrier"),
                color: new AlwaysStoppedAnimation<Color?>(KTestRed),
                onDismiss: OnDismiss);
        }
    }

    private sealed class SecondWidgetWithCompetence : StatelessWidget
    {
        public SecondWidgetWithCompetence(Key? key = null) : base(key: key)
        {
        }

        public override Widget Build(BuildContext context)
        {
            return new Stack(
                children:
                [
                    new ModalBarrier(key: new ValueKey<string>("barrier")),
                    new GestureDetector(
                        onVerticalDragStart: _ => { },
                        behavior: HitTestBehavior.Translucent,
                        child: new Container()),
                ]);
        }
    }

    private sealed class AnimatedSecondWidgetWithCompetence : StatelessWidget
    {
        public AnimatedSecondWidgetWithCompetence(Key? key = null) : base(key: key)
        {
        }

        public override Widget Build(BuildContext context)
        {
            return new Stack(
                children:
                [
                    new AnimatedModalBarrier(
                        key: new ValueKey<string>("barrier"),
                        color: new AlwaysStoppedAnimation<Color?>(KTestRed)),
                    new GestureDetector(
                        onVerticalDragStart: _ => { },
                        behavior: HitTestBehavior.Translucent,
                        child: new Container()),
                ]);
        }
    }
}
