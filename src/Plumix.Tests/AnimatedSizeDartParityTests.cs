using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/animated_size_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimatedSizeDartParityTests
{
    [Fact(DisplayName = "AnimatedSize animates forwards then backwards with stable-sized children")]
    public void AnimatesForwardsThenBackwardsWithStableSizedChildren()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: new AnimatedSize(
            duration: TimeSpan.FromMilliseconds(200),
            child: new SizedBox(width: 100.0, height: 100.0))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<AnimatedSize>());
        Assert.Equal(100.0, box.Size.Width);
        Assert.Equal(100.0, box.Size.Height);

        tester.PumpWidget(new Center(child: new AnimatedSize(
            duration: TimeSpan.FromMilliseconds(200),
            child: new SizedBox(width: 200.0, height: 200.0))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        box = tester.RenderObject<RenderBox>(Find.ByType<AnimatedSize>());
        Assert.Equal(150.0, box.Size.Width);
        Assert.Equal(150.0, box.Size.Height);

        var context = new TestPaintingContext();
        box.Paint(context, Offset.Zero);
        Assert.Equal("PushClipRect", context.Invocations[0]);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        box = tester.RenderObject<RenderBox>(Find.ByType<AnimatedSize>());
        Assert.Equal(200.0, box.Size.Width);
        Assert.Equal(200.0, box.Size.Height);

        tester.PumpWidget(new Center(child: new AnimatedSize(
            duration: TimeSpan.FromMilliseconds(200),
            child: new SizedBox(width: 100.0, height: 100.0))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        box = tester.RenderObject<RenderBox>(Find.ByType<AnimatedSize>());
        Assert.Equal(150.0, box.Size.Width);
        Assert.Equal(150.0, box.Size.Height);

        context = new TestPaintingContext();
        box.Paint(context, Offset.Zero);
        Assert.Equal("PaintChild", context.Invocations[0]);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        box = tester.RenderObject<RenderBox>(Find.ByType<AnimatedSize>());
        Assert.Equal(100.0, box.Size.Width);
        Assert.Equal(100.0, box.Size.Height);
    }

    [Fact(DisplayName = "AnimatedSize calls onEnd when animation is completed")]
    public void CallsOnEndWhenAnimationIsCompleted()
    {
        using var tester = new FrameworkDartTester();
        int callCount = 0;
        void HandleEnd()
        {
            callCount++;
        }

        tester.PumpWidget(new Center(child: new AnimatedSize(
            onEnd: HandleEnd,
            duration: TimeSpan.FromMilliseconds(200),
            child: new SizedBox(width: 100.0, height: 100.0))));

        Assert.Equal(0, callCount);

        tester.PumpWidget(new Center(child: new AnimatedSize(
            onEnd: HandleEnd,
            duration: TimeSpan.FromMilliseconds(200),
            child: new SizedBox(width: 200.0, height: 200.0))));

        Assert.Equal(0, callCount);
        tester.PumpAndSettle();
        Assert.Equal(1, callCount);

        tester.PumpWidget(new Center(child: new AnimatedSize(
            onEnd: HandleEnd,
            duration: TimeSpan.FromMilliseconds(200),
            child: new SizedBox(width: 100.0, height: 100.0))));

        tester.PumpAndSettle();
        Assert.Equal(2, callCount);
    }

    [Fact(DisplayName = "AnimatedSize clamps animated size to constraints")]
    public void ClampsAnimatedSizeToConstraints()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: SizedBox.Square(
            dimension: 100.0,
            child: new AnimatedSize(
                duration: TimeSpan.FromMilliseconds(200),
                child: SizedBox.Square(dimension: 100.0)))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<AnimatedSize>());
        Assert.Equal(100.0, box.Size.Width);
        Assert.Equal(100.0, box.Size.Height);

        // Attempt to animate beyond the outer SizedBox.
        tester.PumpWidget(new Center(child: SizedBox.Square(
            dimension: 100.0,
            child: new AnimatedSize(
                duration: TimeSpan.FromMilliseconds(200),
                child: SizedBox.Square(dimension: 200.0)))));

        // Verify that animated size is the same as the outer SizedBox.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        box = tester.RenderObject<RenderBox>(Find.ByType<AnimatedSize>());
        Assert.Equal(100.0, box.Size.Width);
        Assert.Equal(100.0, box.Size.Height);
    }

    [Fact(DisplayName = "AnimatedSize tracks unstable child, then resumes animation when child stabilizes")]
    public void TracksUnstableChildThenResumesAnimationWhenChildStabilizes()
    {
        using var tester = new FrameworkDartTester();
        void PumpMillis(int millis)
        {
            tester.Pump(TimeSpan.FromMilliseconds(millis));
        }

        void Verify(double? size = null, RenderAnimatedSizeState? state = null)
        {
            Assert.True(size != null || state != null);
            RenderAnimatedSize box = tester.RenderObject<RenderAnimatedSize>(Find.ByType<AnimatedSize>());
            if (size != null)
            {
                Assert.Equal(size, box.Size.Width);
                Assert.Equal(size, box.Size.Height);
            }
            if (state != null)
            {
                Assert.Equal(state, box.State);
            }
        }

        tester.PumpWidget(new Center(child: new AnimatedSize(
            duration: TimeSpan.FromMilliseconds(200),
            child: new AnimatedContainer(duration: TimeSpan.FromMilliseconds(100), width: 100.0, height: 100.0))));

        Verify(size: 100.0, state: RenderAnimatedSizeState.Stable);

        // Animate child size from 100 to 200 slowly (100ms).
        tester.PumpWidget(new Center(child: new AnimatedSize(
            duration: TimeSpan.FromMilliseconds(200),
            child: new AnimatedContainer(duration: TimeSpan.FromMilliseconds(100), width: 200.0, height: 200.0))));

        // Make sure animation proceeds at child's pace, with AnimatedSize
        // tightly tracking the child's size.
        Verify(state: RenderAnimatedSizeState.Stable);
        PumpMillis(1);
        // register change
        Verify(state: RenderAnimatedSizeState.Changed);
        PumpMillis(49);
        Verify(size: 150.0, state: RenderAnimatedSizeState.Unstable);
        PumpMillis(50);
        Verify(size: 200.0, state: RenderAnimatedSizeState.Unstable);

        // Stabilize size
        PumpMillis(50);
        Verify(size: 200.0, state: RenderAnimatedSizeState.Stable);

        // Quickly (in 1ms) change size back to 100
        tester.PumpWidget(new Center(child: new AnimatedSize(
            duration: TimeSpan.FromMilliseconds(200),
            child: new AnimatedContainer(duration: TimeSpan.FromMilliseconds(1), width: 100.0, height: 100.0))));

        Verify(size: 200.0, state: RenderAnimatedSizeState.Stable);
        PumpMillis(1);
        // register change
        Verify(state: RenderAnimatedSizeState.Changed);
        PumpMillis(100);
        Verify(size: 150.0, state: RenderAnimatedSizeState.Stable);
        PumpMillis(100);
        Verify(size: 100.0, state: RenderAnimatedSizeState.Stable);
    }

    [Fact(DisplayName = "AnimatedSize resyncs its animation controller")]
    public void ResyncsItsAnimationController()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: new AnimatedSize(
            duration: TimeSpan.FromMilliseconds(200),
            child: new SizedBox(width: 100.0, height: 100.0))));

        tester.PumpWidget(new Center(child: new AnimatedSize(
            duration: TimeSpan.FromMilliseconds(200),
            child: new SizedBox(width: 200.0, height: 100.0))));

        tester.Pump(TimeSpan.FromMilliseconds(100));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<AnimatedSize>());
        Assert.Equal(150.0, box.Size.Width);
    }

    [Fact(DisplayName = "AnimatedSize does not run animation unnecessarily")]
    public void DoesNotRunAnimationUnnecessarily()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: new AnimatedSize(
            duration: TimeSpan.FromMilliseconds(200),
            child: new SizedBox(width: 100.0, height: 100.0))));

        for (int i = 0; i < 20; i++)
        {
            RenderAnimatedSize box = tester.RenderObject<RenderAnimatedSize>(Find.ByType<AnimatedSize>());
            Assert.Equal(100.0, box.Size.Width);
            Assert.Equal(100.0, box.Size.Height);
            Assert.Equal(RenderAnimatedSizeState.Stable, box.State);
            Assert.False(box.IsAnimating);
            tester.Pump(TimeSpan.FromMilliseconds(10));
        }
    }

    [Fact(DisplayName = "AnimatedSize can set and update clipBehavior")]
    public void CanSetAndUpdateClipBehavior()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: new AnimatedSize(
            duration: TimeSpan.FromMilliseconds(200),
            child: new SizedBox(width: 100.0, height: 100.0))));

        // By default, clipBehavior should be Clip.hardEdge
        RenderAnimatedSize renderObject = tester.RenderObject<RenderAnimatedSize>(Find.ByType<AnimatedSize>());
        Assert.Equal(Clip.HardEdge, renderObject.ClipBehavior);

        foreach (Clip clip in Enum.GetValues<Clip>())
        {
            tester.PumpWidget(new Center(child: new AnimatedSize(
                duration: TimeSpan.FromMilliseconds(200),
                clipBehavior: clip,
                child: new SizedBox(width: 100.0, height: 100.0))));
            Assert.Equal(clip, renderObject.ClipBehavior);
        }
    }

    [Fact(DisplayName = "AnimatedSize works wrapped in IntrinsicHeight and Wrap")]
    public void WorksWrappedInIntrinsicHeightAndWrap()
    {
        using var tester = new FrameworkDartTester();
        void PumpWidget(Size size, TimeSpan? duration = null)
        {
            tester.PumpWidget(
                new Center(child: new IntrinsicHeight(child: new Wrap(
                    textDirection: TextDirection.Ltr,
                    children:
                    [
                        new AnimatedSize(
                            duration: TimeSpan.FromMilliseconds(200),
                            curve: Curves.EaseInOutBack,
                            child: new SizedBox(width: size.Width, height: size.Height)),
                    ]))),
                duration: duration);
        }

        PumpWidget(new Size(100.0, 100.0));
        Assert.Equal(new Size(100.0, 100.0), tester.RenderObject<RenderBox>(Find.ByType<IntrinsicHeight>()).Size);

        PumpWidget(new Size(150.0, 200.0));
        Assert.Equal(new Size(100.0, 100.0), tester.RenderObject<RenderBox>(Find.ByType<IntrinsicHeight>()).Size);

        // Each pump triggers verification of dry layout.
        for (int total = 0; total < 200; total += 10)
        {
            tester.Pump(TimeSpan.FromMilliseconds(10));
        }
        Assert.Equal(new Size(150.0, 200.0), tester.RenderObject<RenderBox>(Find.ByType<IntrinsicHeight>()).Size);

        // Change every pump
        PumpWidget(new Size(100.0, 100.0));
        Assert.Equal(new Size(150.0, 200.0), tester.RenderObject<RenderBox>(Find.ByType<IntrinsicHeight>()).Size);

        PumpWidget(new Size(111.0, 111.0), TimeSpan.FromMilliseconds(10));
        Assert.Equal(new Size(111.0, 111.0), tester.RenderObject<RenderBox>(Find.ByType<IntrinsicHeight>()).Size);

        PumpWidget(new Size(222.0, 222.0), TimeSpan.FromMilliseconds(10));
        Assert.Equal(new Size(222.0, 222.0), tester.RenderObject<RenderBox>(Find.ByType<IntrinsicHeight>()).Size);
    }

    [Fact(DisplayName = "AnimatedSize re-attach with interrupted animation")]
    public void ReAttachWithInterruptedAnimation()
    {
        using var tester = new FrameworkDartTester();
        Key key1 = new ValueKey<string>("key1");
        Key key2 = new ValueKey<string>("key2");
        StateSetter setState = null!;
        var childSize = Size.Square(100.0);
        Widget animatedSize = new Center(
            key: new LabeledGlobalKey<State>("animated size"),
            child: SizedBox.FromSize(
                size: Size.Square(200.0),
                child: new Center(child: new AnimatedSize(
                    duration: TimeSpan.FromSeconds(1),
                    child: new StatefulBuilder(builder: (context, stateSetter) =>
                    {
                        setState = stateSetter;
                        return SizedBox.FromSize(size: childSize);
                    })))));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Row(
                children:
                [
                    new SizedBox(key: key1, height: 200.0, child: animatedSize),
                    new SizedBox(key: key2, height: 200.0),
                ])));

        setState(() => childSize = Size.Square(150.0));
        // Kick off the resizing animation.
        tester.Pump();

        // Immediately reparent the AnimatedSize subtree to a different parent
        // with the same incoming constraints.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Row(
                children:
                [
                    new SizedBox(key: key1, height: 200.0),
                    new SizedBox(key: key2, height: 200.0, child: animatedSize),
                ])));

        Assert.Equal(Size.Square(100.0), tester.RenderObject<RenderBox>(Find.ByType<AnimatedSize>()).Size);
        tester.PumpAndSettle();
        // The animatedSize widget animates to the right size.
        Assert.Equal(Size.Square(150.0), tester.RenderObject<RenderBox>(Find.ByType<AnimatedSize>()).Size);
    }

    [DebugOnlyFact(DisplayName = "AnimatedSize disposes animation and controller")]
    public void DisposesAnimationAndController()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: new AnimatedSize(
            duration: TimeSpan.FromMilliseconds(200),
            child: new SizedBox(width: 100.0, height: 100.0))));

        RenderAnimatedSize box = tester.RenderObject<RenderAnimatedSize>(Find.ByType<AnimatedSize>());

        tester.PumpWidget(new Center());

        Assert.NotNull(box.DebugAnimation);
        Assert.True(box.DebugAnimation!.IsDisposed);
        Assert.NotNull(box.DebugController);
        Assert.ThrowsAny<AssertionError>(() => box.DebugController!.Dispose());
    }

    [Fact(DisplayName = "AnimatedSize does not crash at zero size")]
    public void AnimatedSizeDoesNotCrashAtZeroSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new AnimatedSize(
                duration: TimeSpan.FromMilliseconds(300),
                child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<AnimatedSize>()));
    }

    private sealed class TestPaintingContext() : PaintingContext(new OffsetLayer())
    {
        public List<string> Invocations { get; } = [];

        public override void PaintChild(RenderObject child, Offset offset) => Invocations.Add(nameof(PaintChild));

        public override ClipRectLayer? PushClipRect(
            bool needsCompositing,
            Offset offset,
            Rect clipRect,
            PaintingContextCallback painter,
            Clip clipBehavior = Clip.HardEdge,
            ClipRectLayer? oldLayer = null)
        {
            Invocations.Add(nameof(PushClipRect));
            return null;
        }
    }
}
