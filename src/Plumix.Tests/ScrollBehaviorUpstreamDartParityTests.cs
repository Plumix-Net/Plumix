using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_behavior_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollBehaviorUpstreamDartParityTests : UpstreamDartTestBase
{
    private static GestureVelocityTrackerBuilder LastCreatedBuilder = null!;

    [DebugOnlyTheory(DisplayName = "Assert in buildScrollbar that controller != null when using it")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void AssertInBuildScrollbarThatControllerNullWhenUsingIt(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var defaultBehavior = new ScrollBehavior();
        BuildContext capturedContext = null!;

        tester.PumpWidget(new ScrollConfiguration(
            behavior: new ScrollBehavior().CopyWith(scrollbars: false),
            child: new SingleChildScrollView(child: new Builder(builder: context =>
            {
                capturedContext = context;
                return new Container(height: 1000.0);
            }))));

        var details = new ScrollableDetails(Direction: AxisDirection.Down);
        Widget child = new Container();

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.IOS:
            {
                // Does not throw if we aren't using it.
                defaultBehavior.BuildScrollbar(capturedContext, child, details);
                break;
            }
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
            {
                AssertionError error1 = Assert.ThrowsAny<AssertionError>(() => defaultBehavior.BuildScrollbar(
                    capturedContext,
                    child,
                    details));
                Assert.Contains("details.controller != null", error1.ToString());
                break;
            }
        }
    }

    [Fact(DisplayName = "_WrappedScrollBehavior shouldNotify test")]
    public void WrappedScrollBehaviorShouldNotifyTest()
    {
        using FrameworkDartTester tester = CreateTester();
        ScrollBehavior behavior1 = new ScrollBehavior().CopyWith();
        ScrollBehavior behavior2 = new ScrollBehavior().CopyWith();

        Assert.False(behavior1.ShouldNotify(behavior2));
    }

    [Fact(DisplayName = "Inherited ScrollConfiguration changed")]
    public void InheritedScrollConfigurationChanged()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>("scrollable");
        TestScrollBehavior? behavior = null;
        ScrollPositionWithSingleContext position = null!;

        Widget scrollView = new SingleChildScrollView(
            key: key,
            child: new Builder(builder: context =>
            {
                behavior = (TestScrollBehavior)ScrollConfiguration.Of(context);
                position = (ScrollPositionWithSingleContext)Scrollable.Of(context).Position;
                return new Container(height: 1000.0);
            }));

        tester.PumpWidget(new ScrollConfiguration(behavior: new TestScrollBehavior(true), child: scrollView));

        Assert.NotNull(behavior);
        Assert.True(behavior!.Flag);
        Assert.IsAssignableFrom<ClampingScrollPhysics>(position.Physics);
        Assert.IsAssignableFrom<VelocityTracker>(LastCreatedBuilder(new PointerDownEvent()));
        IScrollMetrics metrics = position.CopyWith();
        Assert.Equal(400.0, metrics.ExtentAfter);
        Assert.Equal(600.0, metrics.ViewportDimension);

        // Same Scrollable, different ScrollConfiguration
        tester.PumpWidget(new ScrollConfiguration(behavior: new TestScrollBehavior(false), child: scrollView));

        Assert.NotNull(behavior);
        Assert.False(behavior!.Flag);
        Assert.IsAssignableFrom<BouncingScrollPhysics>(position.Physics);
        Assert.IsAssignableFrom<IOSScrollViewFlingVelocityTracker>(LastCreatedBuilder(new PointerDownEvent()));
        // Regression test for https://github.com/flutter/flutter/issues/5856
        metrics = position.CopyWith();
        Assert.Equal(400.0, metrics.ExtentAfter);
        Assert.Equal(600.0, metrics.ViewportDimension);
    }

    [Theory(DisplayName = "ScrollBehavior default android overscroll indicator")]
    [InlineData(TargetPlatform.Android)]
    public void ScrollBehaviorDefaultAndroidOverscrollIndicator(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ScrollConfiguration(
                behavior: new ScrollBehavior(),
                child: new ListView(
                    children: [new SizedBox(height: 1000.0, width: 1000.0, child: new Text("Test"))]))));

        Finds.Nothing(Find.ByType<StretchingOverscrollIndicator>());
        Finds.OneWidget(Find.ByType<GlowingOverscrollIndicator>());
    }

    [Theory(DisplayName = "ScrollBehavior multitouchDragStrategy test - 1")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ScrollBehaviorMultitouchDragStrategyTest1(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var behavior1 = new ScrollBehavior();
        ScrollBehavior behavior2 = new ScrollBehavior().CopyWith(
            multitouchDragStrategy: MultitouchDragStrategy.SumAllPointers);
        var controller = new ScrollController();
        AddTearDown(() => controller.Dispose());

        Widget BuildFrame(ScrollBehavior behavior)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ScrollConfiguration(
                    behavior: behavior,
                    child: new ListView(
                        controller: controller,
                        children: [new SizedBox(height: 1000.0, width: 1000.0, child: new Text("I Love Flutter!"))])));
        }

        tester.PumpWidget(BuildFrame(behavior1));

        Assert.Equal(0.0, controller.Position.Pixels);

        Offset listLocation = tester.GetCenter(Find.ByType<ListView>());

        TestGesture gesture1 = tester.CreateGesture(pointer: 1);
        gesture1.Down(listLocation);
        tester.Pump();

        TestGesture gesture2 = tester.CreateGesture(pointer: 2);
        gesture2.Down(listLocation);
        tester.Pump();

        gesture1.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();

        gesture2.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();

        // The default multitouchDragStrategy is 'latestPointer' or 'averageBoundaryPointers,
        // the received delta should be 50.0.
        Assert.Equal(50.0, controller.Position.Pixels);

        // Change to sumAllPointers.
        tester.PumpWidget(BuildFrame(behavior2));

        gesture1.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();

        gesture2.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();

        // All active pointers be tracked.
        Assert.Equal(50.0 + 50.0 + 50.0, controller.Position.Pixels);
    }

    [Theory(DisplayName = "ScrollBehavior multitouchDragStrategy test (non-Apple platforms) - 2")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Windows)]
    public void ScrollBehaviorMultitouchDragStrategyTestNonApplePlatforms2(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var behavior1 = new ScrollBehavior();
        ScrollBehavior behavior2 = new ScrollBehavior().CopyWith(
            multitouchDragStrategy: MultitouchDragStrategy.AverageBoundaryPointers);
        var controller = new ScrollController();
        BuildContext capturedContext = null!;
        AddTearDown(() => controller.Dispose());

        Widget BuildFrame(ScrollBehavior behavior)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ScrollConfiguration(
                    behavior: behavior,
                    child: new Builder(builder: context =>
                    {
                        capturedContext = context;
                        return new ListView(
                            controller: controller,
                            children:
                            [
                                new SizedBox(height: 1000.0, width: 1000.0, child: new Text("I Love Flutter!")),
                            ]);
                    })));
        }

        tester.PumpWidget(BuildFrame(behavior1));

        Assert.Equal(0.0, controller.Position.Pixels);

        Offset listLocation = tester.GetCenter(Find.ByType<ListView>());

        TestGesture gesture1 = tester.CreateGesture(pointer: 1);
        gesture1.Down(listLocation);
        tester.Pump();

        TestGesture gesture2 = tester.CreateGesture(pointer: 2);
        gesture2.Down(listLocation);
        tester.Pump();

        gesture1.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();

        gesture2.MoveBy(new Offset(0.0, -40.0));
        tester.Pump();

        // The default multitouchDragStrategy is latestPointer.
        // Only the latest active pointer be tracked.
        ScrollBehavior scrollBehavior = ScrollConfiguration.Of(capturedContext);
        Assert.Equal(MultitouchDragStrategy.LatestPointer, scrollBehavior.GetMultitouchDragStrategy(capturedContext));
        Assert.Equal(40.0, controller.Position.Pixels);

        // Change to averageBoundaryPointers.
        tester.PumpWidget(BuildFrame(behavior2));

        gesture1.MoveBy(new Offset(0.0, -70.0));
        tester.Pump();

        gesture2.MoveBy(new Offset(0.0, -60.0));
        tester.Pump();

        Assert.Equal(40.0 + 70.0, controller.Position.Pixels);
    }

    [Theory(DisplayName = "ScrollBehavior multitouchDragStrategy test (Apple platforms) - 3")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void ScrollBehaviorMultitouchDragStrategyTestApplePlatforms3(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var behavior1 = new ScrollBehavior();
        ScrollBehavior behavior2 = new ScrollBehavior().CopyWith(
            multitouchDragStrategy: MultitouchDragStrategy.LatestPointer);
        var controller = new ScrollController();
        BuildContext capturedContext = null!;
        AddTearDown(() => controller.Dispose());

        Widget BuildFrame(ScrollBehavior behavior)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ScrollConfiguration(
                    behavior: behavior,
                    child: new Builder(builder: context =>
                    {
                        capturedContext = context;
                        return new ListView(
                            controller: controller,
                            children:
                            [
                                new SizedBox(height: 1000.0, width: 1000.0, child: new Text("I Love Flutter!")),
                            ]);
                    })));
        }

        tester.PumpWidget(BuildFrame(behavior1));

        Assert.Equal(0.0, controller.Position.Pixels);

        Offset listLocation = tester.GetCenter(Find.ByType<ListView>());

        TestGesture gesture1 = tester.CreateGesture(pointer: 1);
        gesture1.Down(listLocation);
        tester.Pump();

        TestGesture gesture2 = tester.CreateGesture(pointer: 2);
        gesture2.Down(listLocation);
        tester.Pump();

        gesture1.MoveBy(new Offset(0.0, -40.0));
        tester.Pump();

        gesture2.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();

        // The default multitouchDragStrategy is averageBoundaryPointers.
        ScrollBehavior scrollBehavior = ScrollConfiguration.Of(capturedContext);
        Assert.Equal(
            MultitouchDragStrategy.AverageBoundaryPointers,
            scrollBehavior.GetMultitouchDragStrategy(capturedContext));
        Assert.Equal(50.0, controller.Position.Pixels);

        // Change to latestPointer.
        tester.PumpWidget(BuildFrame(behavior2));

        gesture1.MoveBy(new Offset(0.0, -50.0));
        tester.Pump();

        gesture2.MoveBy(new Offset(0.0, -40.0));
        tester.Pump();

        Assert.Equal(50.0 + 40.0, controller.Position.Pixels);
    }

    [Fact(DisplayName = "ScrollBehavior configuration is maintained over multiple copies dragDevices")]
    public void DragDevices()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/91673
        var defaultBehavior = new ScrollBehavior();
        Assert.Equal(
            [
                PointerDeviceKind.Touch,
                PointerDeviceKind.Stylus,
                PointerDeviceKind.InvertedStylus,
                PointerDeviceKind.Trackpad,
                PointerDeviceKind.Unknown,
            ],
            defaultBehavior.DragDevices);

        // Use copyWith to modify drag devices
        ScrollBehavior onceCopiedBehavior = defaultBehavior.CopyWith(
            dragDevices: Enum.GetValues<PointerDeviceKind>().ToHashSet());
        Assert.Equal(Enum.GetValues<PointerDeviceKind>().ToHashSet(), onceCopiedBehavior.DragDevices);

        // Copy again. The previously modified drag devices should carry over.
        ScrollBehavior twiceCopiedBehavior = onceCopiedBehavior.CopyWith();
        Assert.Equal(Enum.GetValues<PointerDeviceKind>().ToHashSet(), twiceCopiedBehavior.DragDevices);
    }

    [Fact(DisplayName = "ScrollBehavior configuration is maintained over multiple copies physics")]
    public void Physics()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/91673
        ScrollPhysics defaultPhysics = null!;
        ScrollPhysics onceCopiedPhysics = null!;
        ScrollPhysics twiceCopiedPhysics = null!;

        tester.PumpWidget(new ScrollConfiguration(
            behavior: new ScrollBehavior(),
            child: new Builder(builder: context =>
            {
                ScrollBehavior defaultBehavior = ScrollConfiguration.Of(context);
                // Copy once to change physics
                defaultPhysics = defaultBehavior.GetScrollPhysics(context);
                return new ScrollConfiguration(
                    behavior: defaultBehavior.CopyWith(physics: new BouncingScrollPhysics()),
                    child: new Builder(builder: context =>
                    {
                        ScrollBehavior onceCopiedBehavior = ScrollConfiguration.Of(context);
                        onceCopiedPhysics = onceCopiedBehavior.GetScrollPhysics(context);
                        return new ScrollConfiguration(
                            behavior: onceCopiedBehavior.CopyWith(),
                            child: new Builder(builder: context =>
                            {
                                twiceCopiedPhysics = ScrollConfiguration.Of(context).GetScrollPhysics(context);
                                return new SingleChildScrollView(child: new Container(height: 1000.0));
                            }));
                    }));
            })));

        Assert.Equal(
            new ClampingScrollPhysics(parent: new RangeMaintainingScrollPhysics()).ToString(),
            defaultPhysics!.ToString());
        Assert.Equal(new BouncingScrollPhysics().ToString(), onceCopiedPhysics!.ToString());
        Assert.Equal(new BouncingScrollPhysics().ToString(), twiceCopiedPhysics!.ToString());
    }

    private static Widget Wrap(ScrollBehavior behavior)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(Size: new Size(500.0, 500.0)),
                child: new ScrollConfiguration(
                    behavior: behavior,
                    child: new Builder(builder: context => new SingleChildScrollView(child: new Container(
                        height: 1000.0))))));
    }

    [Theory(DisplayName = "ScrollBehavior configuration is maintained over multiple copies scrollbar")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void Scrollbar(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/91673
        var defaultBehavior = new ScrollBehavior();
        tester.PumpWidget(Wrap(defaultBehavior));
        // Default adds a scrollbar
        Finds.OneWidget(Find.ByType<RawScrollbar>());
        ScrollBehavior onceCopiedBehavior = defaultBehavior.CopyWith(scrollbars: false);

        tester.PumpWidget(Wrap(onceCopiedBehavior));
        // Copy does not add scrollbar
        Finds.Nothing(Find.ByType<RawScrollbar>());
        ScrollBehavior twiceCopiedBehavior = onceCopiedBehavior.CopyWith();

        tester.PumpWidget(Wrap(twiceCopiedBehavior));
        // Second copy maintains scrollbar setting
        Finds.Nothing(Find.ByType<RawScrollbar>());
    }

    [Theory(DisplayName = "ScrollBehavior configuration is maintained over multiple copies overscroll")]
    [InlineData(TargetPlatform.Android)]
    public void Overscroll(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/91673
        var defaultBehavior = new ScrollBehavior();
        tester.PumpWidget(Wrap(defaultBehavior));
        // Default adds a glowing overscroll indicator
        Finds.OneWidget(Find.ByType<GlowingOverscrollIndicator>());
        ScrollBehavior onceCopiedBehavior = defaultBehavior.CopyWith(overscroll: false);

        tester.PumpWidget(Wrap(onceCopiedBehavior));
        // Copy does not add indicator
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
        ScrollBehavior twiceCopiedBehavior = onceCopiedBehavior.CopyWith();

        tester.PumpWidget(Wrap(twiceCopiedBehavior));
        // Second copy maintains overscroll setting
        Finds.Nothing(Find.ByType<GlowingOverscrollIndicator>());
    }

    private sealed class TestScrollBehavior : ScrollBehavior
    {
        public bool Flag { get; }

        public TestScrollBehavior(bool flag)
        {
            Flag = flag;
        }

        public override ScrollPhysics GetScrollPhysics(BuildContext context)
        {
            return Flag ? new ClampingScrollPhysics() : new BouncingScrollPhysics();
        }

        public override bool ShouldNotify(ScrollBehavior old) => Flag != ((TestScrollBehavior)old).Flag;

        public override GestureVelocityTrackerBuilder VelocityTrackerBuilder(BuildContext context)
        {
            LastCreatedBuilder = Flag
                ? ev => /* ctor VelocityTracker.withKind */ new VelocityTracker(ev.Kind)
                : ev => new IOSScrollViewFlingVelocityTracker(ev.Kind);
            return LastCreatedBuilder;
        }
    }
}
