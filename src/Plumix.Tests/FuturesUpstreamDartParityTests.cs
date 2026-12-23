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

// Dart parity source: flutter/packages/flutter/test/animation/futures_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FuturesUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "awaiting animation controllers - using direct future")]
    public void AwaitingAnimationControllersUsingDirectFuture()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        var controller2 = new AnimationController(duration: TimeSpan.FromMilliseconds(600), vsync: new TestVSync());
        var controller3 = new AnimationController(duration: TimeSpan.FromMilliseconds(300), vsync: new TestVSync());
        List<string> log = [];
        async Task RunTest()
        {
            log.Add("a");
            // t=0
            await controller1.Forward();
            // starts at t=0 again
            log.Add("b");
            // wants to end at t=100 but missed frames until t=150
            await controller2.Forward();
            // starts at t=150
            log.Add("c");
            // wants to end at t=750 but missed frames until t=799
            await controller3.Forward();
            // starts at t=799
            log.Add("d");
        }

        log.Add("start");
        Run(RunTest, log);
        tester.Pump();
        // t=0
        Assert.Equal((string[])["start", "a"], log);
        tester.Pump();
        // t=0 again
        Assert.Equal((string[])["start", "a"], log);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // t=50
        Assert.Equal((string[])["start", "a"], log);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        // t=150
        Assert.Equal((string[])["start", "a", "b"], log);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // t=200
        Assert.Equal((string[])["start", "a", "b"], log);
        tester.Pump(TimeSpan.FromMilliseconds(400));
        // t=600
        Assert.Equal((string[])["start", "a", "b"], log);
        tester.Pump(TimeSpan.FromMilliseconds(199));
        // t=799
        Assert.Equal((string[])["start", "a", "b", "c"], log);
        tester.Pump(TimeSpan.FromMilliseconds(51));
        // t=850
        Assert.Equal((string[])["start", "a", "b", "c"], log);
        tester.Pump(TimeSpan.FromMilliseconds(400));
        // t=1200
        Assert.Equal((string[])["start", "a", "b", "c", "d", "end"], log);
        tester.Pump(TimeSpan.FromMilliseconds(400));
        // t=1600
        Assert.Equal((string[])["start", "a", "b", "c", "d", "end"], log);
    }

    [Fact(DisplayName = "awaiting animation controllers - using orCancel")]
    public void AwaitingAnimationControllersUsingOrCancel()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        var controller2 = new AnimationController(duration: TimeSpan.FromMilliseconds(600), vsync: new TestVSync());
        var controller3 = new AnimationController(duration: TimeSpan.FromMilliseconds(300), vsync: new TestVSync());
        List<string> log = [];
        async Task RunTest()
        {
            log.Add("a");
            // t=0
            await controller1.Forward().OrCancel;
            // starts at t=0 again
            log.Add("b");
            // wants to end at t=100 but missed frames until t=150
            await controller2.Forward().OrCancel;
            // starts at t=150
            log.Add("c");
            // wants to end at t=750 but missed frames until t=799
            await controller3.Forward().OrCancel;
            // starts at t=799
            log.Add("d");
        }

        log.Add("start");
        Run(RunTest, log);
        tester.Pump();
        // t=0
        Assert.Equal((string[])["start", "a"], log);
        tester.Pump();
        // t=0 again
        Assert.Equal((string[])["start", "a"], log);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // t=50
        Assert.Equal((string[])["start", "a"], log);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        // t=150
        Assert.Equal((string[])["start", "a", "b"], log);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // t=200
        Assert.Equal((string[])["start", "a", "b"], log);
        tester.Pump(TimeSpan.FromMilliseconds(400));
        // t=600
        Assert.Equal((string[])["start", "a", "b"], log);
        tester.Pump(TimeSpan.FromMilliseconds(199));
        // t=799
        Assert.Equal((string[])["start", "a", "b", "c"], log);
        tester.Pump(TimeSpan.FromMilliseconds(51));
        // t=850
        Assert.Equal((string[])["start", "a", "b", "c"], log);
        tester.Pump(TimeSpan.FromMilliseconds(400));
        // t=1200
        Assert.Equal((string[])["start", "a", "b", "c", "d", "end"], log);
        tester.Pump(TimeSpan.FromMilliseconds(400));
        // t=1600
        Assert.Equal((string[])["start", "a", "b", "c", "d", "end"], log);
    }

    [Fact(DisplayName = "awaiting animation controllers and failing")]
    public void AwaitingAnimationControllersAndFailing()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        List<string> log = [];
        async Task RunTest()
        {
            try
            {
                log.Add("start");
                await controller1.Forward().OrCancel;
                log.Add("fail");
            }
            catch (TickerCanceled)
            {
                log.Add("caught");
            }
        }

        Run(RunTest, log);
        tester.Pump();
        // start ticker
        Assert.Equal((string[])["start"], log);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal((string[])["start"], log);
        controller1.Dispose();
        Assert.Equal((string[])["start"], log);
        tester.Idle();
        Assert.Equal((string[])["start", "caught", "end"], log);
    }

    [Fact(DisplayName = "creating orCancel future later")]
    public void CreatingOrCancelFutureLater()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        TickerFuture f = controller1.Forward();
        tester.Pump();
        // start ticker
        tester.Pump(TimeSpan.FromMilliseconds(200));
        // end ticker
        Await(f.Task);
        // should be a no-op
        Await(f.OrCancel);
        // should create a resolved future
        Assert.True(true);
    }

    [Fact(DisplayName = "creating orCancel future later")]
    public void CreatingOrCancelFutureLater2()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new AnimationController(duration: TimeSpan.FromMilliseconds(100), vsync: new TestVSync());
        TickerFuture f = controller1.Forward();
        tester.Pump();
        // start ticker
        controller1.Stop();
        // cancel ticker
        bool ok = false;
        try
        {
            Await(f.OrCancel);
        }
        catch (TickerCanceled)
        {
            ok = true;
        }
        Assert.True(ok);
    }

    //  <summary>Dart's <c>runTest().then((_) => log.add('end'))</c>, with the continuations run on the framework
    // loop.</summary>
    private static void Run(Func<Task> test, List<string> log)
    {
        SynchronizationContext? previous = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(FrameworkSynchronizationContext.Instance);
        AddTearDown(() => SynchronizationContext.SetSynchronizationContext(previous));
        _ = RunAndLogEnd();

        async Task RunAndLogEnd()
        {
            await test();
            log.Add("end");
        }
    }
}
