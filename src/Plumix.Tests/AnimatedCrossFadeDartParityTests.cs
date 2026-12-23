using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/animated_cross_fade_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimatedCrossFadeDartParityTests
{
    [Fact(DisplayName = "AnimatedCrossFade test")]
    public void AnimatedCrossFadeTest()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedCrossFade(
                firstChild: new SizedBox(width: 100.0, height: 100.0),
                secondChild: new SizedBox(width: 200.0, height: 200.0),
                duration: TimeSpan.FromMilliseconds(200),
                crossFadeState: CrossFadeState.ShowFirst))));

        Finds.NWidgets(Find.ByType<FadeTransition>(), 2);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<AnimatedCrossFade>());
        Assert.Equal(100.0, box.Size.Width);
        Assert.Equal(100.0, box.Size.Height);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedCrossFade(
                firstChild: new SizedBox(width: 100.0, height: 100.0),
                secondChild: new SizedBox(width: 200.0, height: 200.0),
                duration: TimeSpan.FromMilliseconds(200),
                crossFadeState: CrossFadeState.ShowSecond))));

        tester.Pump(TimeSpan.FromMilliseconds(100));

        Finds.NWidgets(Find.ByType<FadeTransition>(), 2);
        box = tester.RenderObject<RenderBox>(Find.ByType<AnimatedCrossFade>());
        Assert.Equal(150.0, box.Size.Width);
        Assert.Equal(150.0, box.Size.Height);
    }

    [Fact(DisplayName = "AnimatedCrossFade test showSecond")]
    public void AnimatedCrossFadeTestShowSecond()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedCrossFade(
                firstChild: new SizedBox(width: 100.0, height: 100.0),
                secondChild: new SizedBox(width: 200.0, height: 200.0),
                duration: TimeSpan.FromMilliseconds(200),
                crossFadeState: CrossFadeState.ShowSecond))));

        Finds.NWidgets(Find.ByType<FadeTransition>(), 2);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<AnimatedCrossFade>());
        Assert.Equal(200.0, box.Size.Width);
        Assert.Equal(200.0, box.Size.Height);
    }

    [Fact(DisplayName = "AnimatedCrossFade alignment (VISUAL)")]
    public void AnimatedCrossFadeAlignmentVISUAL()
    {
        using var tester = new FrameworkDartTester();
        Key firstKey = new UniqueKey();
        Key secondKey = new UniqueKey();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedCrossFade(
                alignment: Alignment.BottomRight,
                firstChild: new SizedBox(key: firstKey, width: 100.0, height: 100.0),
                secondChild: new SizedBox(key: secondKey, width: 200.0, height: 200.0),
                duration: TimeSpan.FromMilliseconds(200),
                crossFadeState: CrossFadeState.ShowFirst))));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedCrossFade(
                alignment: Alignment.BottomRight,
                firstChild: new SizedBox(key: firstKey, width: 100.0, height: 100.0),
                secondChild: new SizedBox(key: secondKey, width: 200.0, height: 200.0),
                duration: TimeSpan.FromMilliseconds(200),
                crossFadeState: CrossFadeState.ShowSecond))));

        tester.Pump(TimeSpan.FromMilliseconds(100));

        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(firstKey));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(secondKey));
        Assert.Equal(new Offset(275.0, 175.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(275.0, 175.0), box2.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "AnimatedCrossFade alignment (LTR)")]
    public void AnimatedCrossFadeAlignmentLTR()
    {
        using var tester = new FrameworkDartTester();
        Key firstKey = new UniqueKey();
        Key secondKey = new UniqueKey();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedCrossFade(
                alignment: AlignmentDirectional.BottomEnd,
                firstChild: new SizedBox(key: firstKey, width: 100.0, height: 100.0),
                secondChild: new SizedBox(key: secondKey, width: 200.0, height: 200.0),
                duration: TimeSpan.FromMilliseconds(200),
                crossFadeState: CrossFadeState.ShowFirst))));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedCrossFade(
                alignment: AlignmentDirectional.BottomEnd,
                firstChild: new SizedBox(key: firstKey, width: 100.0, height: 100.0),
                secondChild: new SizedBox(key: secondKey, width: 200.0, height: 200.0),
                duration: TimeSpan.FromMilliseconds(200),
                crossFadeState: CrossFadeState.ShowSecond))));

        tester.Pump(TimeSpan.FromMilliseconds(100));

        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(firstKey));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(secondKey));
        Assert.Equal(new Offset(275.0, 175.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(275.0, 175.0), box2.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "AnimatedCrossFade alignment (RTL)")]
    public void AnimatedCrossFadeAlignmentRTL()
    {
        using var tester = new FrameworkDartTester();
        Key firstKey = new UniqueKey();
        Key secondKey = new UniqueKey();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Center(child: new AnimatedCrossFade(
                alignment: AlignmentDirectional.BottomEnd,
                firstChild: new SizedBox(key: firstKey, width: 100.0, height: 100.0),
                secondChild: new SizedBox(key: secondKey, width: 200.0, height: 200.0),
                duration: TimeSpan.FromMilliseconds(200),
                crossFadeState: CrossFadeState.ShowFirst))));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Center(child: new AnimatedCrossFade(
                alignment: AlignmentDirectional.BottomEnd,
                firstChild: new SizedBox(key: firstKey, width: 100.0, height: 100.0),
                secondChild: new SizedBox(key: secondKey, width: 200.0, height: 200.0),
                duration: TimeSpan.FromMilliseconds(200),
                crossFadeState: CrossFadeState.ShowSecond))));

        tester.Pump(TimeSpan.FromMilliseconds(100));

        RenderBox box1 = tester.RenderObject<RenderBox>(Find.ByKey(firstKey));
        RenderBox box2 = tester.RenderObject<RenderBox>(Find.ByKey(secondKey));
        Assert.Equal(new Offset(325.0, 175.0), box1.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(325.0, 175.0), box2.LocalToGlobal(Offset.Zero));
    }

    private static Widget CrossFadeWithWatcher(bool towardsSecond = false)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedCrossFade(
                firstChild: new TickerWatchingWidget(),
                secondChild: new Container(),
                crossFadeState: towardsSecond ? CrossFadeState.ShowSecond : CrossFadeState.ShowFirst,
                duration: TimeSpan.FromMilliseconds(50)));
    }

    [Fact(DisplayName = "AnimatedCrossFade preserves widget state")]
    public void AnimatedCrossFadePreservesWidgetState()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(CrossFadeWithWatcher());

        TickerWatchingWidgetState FindState() => tester.State<TickerWatchingWidgetState>(
            Find.ByType<TickerWatchingWidget>());
        TickerWatchingWidgetState state = FindState();

        tester.PumpWidget(CrossFadeWithWatcher(towardsSecond: true));
        for (int i = 0; i < 3; i += 1)
        {
            tester.Pump(TimeSpan.FromMilliseconds(25));
            Assert.Same(state, FindState());
        }
    }

    [Fact(DisplayName = "AnimatedCrossFade switches off TickerMode and semantics on faded out widget")]
    public void AnimatedCrossFadeSwitchesOffTickerModeAndSemanticsOnFadedOutWidget()
    {
        using var tester = new FrameworkDartTester();
        ExcludeSemantics FindSemantics()
        {
            return tester.Widget<ExcludeSemantics>(Find.Descendant(
                of: Find.ByKey(new ValueKey<CrossFadeState>(CrossFadeState.ShowFirst)),
                matching: Find.ByType<ExcludeSemantics>()));
        }

        tester.PumpWidget(CrossFadeWithWatcher());

        TickerWatchingWidgetState state = tester.State<TickerWatchingWidgetState>(Find.ByType<TickerWatchingWidget>());
        Assert.False(state.Ticker.Muted);
        Assert.False(FindSemantics().Excluding);

        tester.PumpWidget(CrossFadeWithWatcher(towardsSecond: true));
        for (int i = 0; i < 2; i += 1)
        {
            tester.Pump(TimeSpan.FromMilliseconds(25));
            // Animations are kept alive in the middle of cross-fade
            Assert.False(state.Ticker.Muted);
            // Semantics are turned off immediately on the widget that's fading out
            Assert.True(FindSemantics().Excluding);
        }

        // In the final state both animations and semantics should be off on the
        // widget that's faded out.
        tester.Pump(TimeSpan.FromMilliseconds(25));
        Assert.True(state.Ticker.Muted);
        Assert.True(FindSemantics().Excluding);
    }

    [Fact(DisplayName = "AnimatedCrossFade.layoutBuilder")]
    public void AnimatedCrossFadeLayoutBuilder()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedCrossFade(
                firstChild: new Text("AAA", textDirection: TextDirection.Ltr),
                secondChild: new Text("BBB", textDirection: TextDirection.Ltr),
                crossFadeState: CrossFadeState.ShowFirst,
                duration: TimeSpan.FromMilliseconds(50))));
        Finds.OneWidget(Find.Text("AAA"));
        Finds.OneWidget(Find.Text("BBB"));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedCrossFade(
                firstChild: new Text("AAA", textDirection: TextDirection.Ltr),
                secondChild: new Text("BBB", textDirection: TextDirection.Ltr),
                crossFadeState: CrossFadeState.ShowFirst,
                duration: TimeSpan.FromMilliseconds(50),
                layoutBuilder: (a, aKey, b, bKey) => a)));
        Finds.OneWidget(Find.Text("AAA"));
        Finds.Nothing(Find.Text("BBB"));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedCrossFade(
                firstChild: new Text("AAA", textDirection: TextDirection.Ltr),
                secondChild: new Text("BBB", textDirection: TextDirection.Ltr),
                crossFadeState: CrossFadeState.ShowSecond,
                duration: TimeSpan.FromMilliseconds(50),
                layoutBuilder: (a, aKey, b, bKey) => a)));
        Finds.OneWidget(Find.Text("BBB"));
        Finds.Nothing(Find.Text("AAA"));
    }

    [Fact(DisplayName = "AnimatedCrossFade test focus")]
    public void AnimatedCrossFadeTestFocus()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedCrossFade(
                firstChild: new TestButton(onPressed: () => { }, child: new Text("AAA")),
                secondChild: new TestButton(onPressed: () => { }, child: new Text("BBB")),
                crossFadeState: CrossFadeState.ShowFirst,
                duration: TimeSpan.FromMilliseconds(50))));

        FocusNode visibleNode = Focus.Of(tester.Element(Find.Text("AAA")), scopeOk: true);
        visibleNode.RequestFocus();
        tester.Pump();
        Assert.True(visibleNode.HasPrimaryFocus);

        FocusNode hiddenNode = Focus.Of(tester.Element(Find.Text("BBB")), scopeOk: true);
        hiddenNode.RequestFocus();
        tester.Pump();
        Assert.False(hiddenNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "AnimatedCrossFade bottom child can have focus")]
    public void AnimatedCrossFadeBottomChildCanHaveFocus()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedCrossFade(
                firstChild: new TestButton(onPressed: () => { }, child: new Text("AAA")),
                secondChild: new TestButton(onPressed: () => { }, child: new Text("BBB")),
                crossFadeState: CrossFadeState.ShowFirst,
                duration: TimeSpan.FromMilliseconds(50),
                excludeBottomFocus: false)));

        FocusNode visibleNode = Focus.Of(tester.Element(Find.Text("AAA")), scopeOk: true);
        visibleNode.RequestFocus();
        tester.Pump();
        Assert.True(visibleNode.HasPrimaryFocus);

        FocusNode hiddenNode = Focus.Of(tester.Element(Find.Text("BBB")), scopeOk: true);
        hiddenNode.RequestFocus();
        tester.Pump();
        Assert.True(hiddenNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "AnimatedCrossFade second child do not receive touch events")]
    public void AnimatedCrossFadeSecondChildDoNotReceiveTouchEvents()
    {
        using var tester = new FrameworkDartTester();
        int numberOfTouchEventNoticed = 0;

        void BuildAnimatedFrame(CrossFadeState crossFadeState)
        {
            tester.PumpWidget(new SizedBox(
                width: 300.0,
                height: 600.0,
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new AnimatedCrossFade(
                        firstChild: new Text("AAA"),
                        secondChild: new SizedBox(
                            width: double.PositiveInfinity,
                            height: 600.0,
                            child: new TestButton(
                                onPressed: () => numberOfTouchEventNoticed++,
                                child: new Text("BBB"))),
                        crossFadeState: crossFadeState,
                        duration: TimeSpan.FromMilliseconds(50)))));
        }

        void TouchSecondButton()
        {
            TestGesture gestureTouchSecondButton = tester.StartGesture(
                new Offset(150.0, 300.0),
                kind: PointerDeviceKind.Touch);

            gestureTouchSecondButton.Up();
        }

        BuildAnimatedFrame(CrossFadeState.ShowSecond);

        TouchSecondButton();
        Assert.Equal(1, numberOfTouchEventNoticed);

        BuildAnimatedFrame(CrossFadeState.ShowFirst);
        TouchSecondButton();
        TouchSecondButton();

        Assert.Equal(1, numberOfTouchEventNoticed);
    }

    [Fact(DisplayName = "AnimatedCrossFade does not crash at zero area")]
    public void AnimatedCrossFadeDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new AnimatedCrossFade(
                firstChild: new Text("X"),
                secondChild: new Text("Y"),
                crossFadeState: CrossFadeState.ShowFirst,
                duration: TimeSpan.FromSeconds(1))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<AnimatedCrossFade>()));
    }

    [Fact(DisplayName = "AnimatedCrossFade onEnd callback is called when animation completes forward")]
    public void AnimatedCrossFadeOnEndCallbackIsCalledWhenAnimationCompletesForward()
    {
        using var tester = new FrameworkDartTester();
        int onEndCallCount = 0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedCrossFade(
                firstChild: new SizedBox(width: 100.0, height: 100.0),
                secondChild: new SizedBox(width: 200.0, height: 200.0),
                crossFadeState: CrossFadeState.ShowFirst,
                duration: TimeSpan.FromMilliseconds(200),
                onEnd: () => onEndCallCount++)));

        Assert.Equal(0, onEndCallCount);

        // Transition to showSecond.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedCrossFade(
                firstChild: new SizedBox(width: 100.0, height: 100.0),
                secondChild: new SizedBox(width: 200.0, height: 200.0),
                crossFadeState: CrossFadeState.ShowSecond,
                duration: TimeSpan.FromMilliseconds(200),
                onEnd: () => onEndCallCount++)));

        // Pump halfway through animation.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(0, onEndCallCount);

        // Pump to complete animation and settle.
        tester.PumpAndSettle();
        Assert.Equal(1, onEndCallCount);
    }

    [Fact(DisplayName = "AnimatedCrossFade onEnd callback is called when animation completes reverse")]
    public void AnimatedCrossFadeOnEndCallbackIsCalledWhenAnimationCompletesReverse()
    {
        using var tester = new FrameworkDartTester();
        int onEndCallCount = 0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedCrossFade(
                firstChild: new SizedBox(width: 100.0, height: 100.0),
                secondChild: new SizedBox(width: 200.0, height: 200.0),
                crossFadeState: CrossFadeState.ShowSecond,
                duration: TimeSpan.FromMilliseconds(200),
                onEnd: () => onEndCallCount++)));

        Assert.Equal(0, onEndCallCount);

        // Reverse transition to showFirst.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedCrossFade(
                firstChild: new SizedBox(width: 100.0, height: 100.0),
                secondChild: new SizedBox(width: 200.0, height: 200.0),
                crossFadeState: CrossFadeState.ShowFirst,
                duration: TimeSpan.FromMilliseconds(200),
                onEnd: () => onEndCallCount++)));

        // Pump halfway through animation.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(0, onEndCallCount);

        // Pump to complete animation and settle.
        tester.PumpAndSettle();
        Assert.Equal(1, onEndCallCount);
    }

    [Fact(DisplayName = "AnimatedCrossFade onEnd callback is called for each animation cycle")]
    public void AnimatedCrossFadeOnEndCallbackIsCalledForEachAnimationCycle()
    {
        using var tester = new FrameworkDartTester();
        int onEndCallCount = 0;

        Widget BuildWidget(CrossFadeState state)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new AnimatedCrossFade(
                    firstChild: new SizedBox(width: 100.0, height: 100.0),
                    secondChild: new SizedBox(width: 200.0, height: 200.0),
                    crossFadeState: state,
                    duration: TimeSpan.FromMilliseconds(200),
                    onEnd: () => onEndCallCount++));
        }

        tester.PumpWidget(BuildWidget(CrossFadeState.ShowFirst));
        Assert.Equal(0, onEndCallCount);

        // First forward transition.
        tester.PumpWidget(BuildWidget(CrossFadeState.ShowSecond));
        tester.PumpAndSettle();
        Assert.Equal(1, onEndCallCount);

        // First reverse transition.
        tester.PumpWidget(BuildWidget(CrossFadeState.ShowFirst));
        tester.PumpAndSettle();
        Assert.Equal(2, onEndCallCount);

        // Second forward transition.
        tester.PumpWidget(BuildWidget(CrossFadeState.ShowSecond));
        tester.PumpAndSettle();
        Assert.Equal(3, onEndCallCount);
    }

    [Fact(DisplayName = "AnimatedCrossFade clipBehavior defaults to hardEdge")]
    public void AnimatedCrossFadeClipBehaviorDefaultsToHardEdge()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedCrossFade(
                firstChild: new SizedBox(width: 100.0, height: 100.0),
                secondChild: new SizedBox(width: 200.0, height: 200.0),
                duration: TimeSpan.FromMilliseconds(200),
                crossFadeState: CrossFadeState.ShowFirst))));

        ClipRect clipRectWidget = tester.Widget<ClipRect>(Find.ByType<ClipRect>());
        Assert.Equal(Clip.HardEdge, clipRectWidget.ClipBehavior);

        AnimatedSize animatedSizeWidget = tester.Widget<AnimatedSize>(Find.ByType<AnimatedSize>());
        Assert.Equal(Clip.HardEdge, animatedSizeWidget.ClipBehavior);
    }

    [Fact(DisplayName = "AnimatedCrossFade clipBehavior is forwarded to ClipRect and AnimatedSize")]
    public void AnimatedCrossFadeClipBehaviorIsForwardedToClipRectAndAnimatedSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new AnimatedCrossFade(
                firstChild: new SizedBox(width: 100.0, height: 100.0),
                secondChild: new SizedBox(width: 200.0, height: 200.0),
                duration: TimeSpan.FromMilliseconds(200),
                crossFadeState: CrossFadeState.ShowFirst,
                clipBehavior: Clip.None))));

        ClipRect clipRectWidget = tester.Widget<ClipRect>(Find.ByType<ClipRect>());
        Assert.Equal(Clip.None, clipRectWidget.ClipBehavior);

        AnimatedSize animatedSizeWidget = tester.Widget<AnimatedSize>(Find.ByType<AnimatedSize>());
        Assert.Equal(Clip.None, animatedSizeWidget.ClipBehavior);
    }

    private sealed class TickerWatchingWidget : StatefulWidget
    {
        public TickerWatchingWidget()
        {
        }

        public override State CreateState() => new TickerWatchingWidgetState();
    }

    private sealed class TickerWatchingWidgetState : State<TickerWatchingWidget>
    {
        public Ticker Ticker { get; set; } = null!;

        public override void InitState()
        {
            base.InitState();
            Ticker = DartMatchers.Also(
                CreateTicker(_ => { }),
                it =>
                {
                    it.Start();
                });
        }

        public override Widget Build(BuildContext context) => new Container();

        public override void Dispose()
        {
            Ticker.Dispose();
            base.Dispose();
        }
    }
}
