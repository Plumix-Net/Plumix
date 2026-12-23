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

// Dart parity source: flutter/packages/flutter/test/widgets/ticker_provider_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TickerProviderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "TickerMode")]
    public void TickerMode()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget widget = new TickerMode(enabled: false, child: new TickerWidget());
        widget.ToString();

        tester.PumpWidget(widget);

        Assert.Equal(0, tester.Binding.TransientCallbackCount);

        tester.PumpWidget(new TickerMode(enabled: true, child: new TickerWidget()));

        Assert.Equal(1, tester.Binding.TransientCallbackCount);

        tester.PumpWidget(new TickerMode(enabled: false, child: new TickerWidget()));

        Assert.Equal(0, tester.Binding.TransientCallbackCount);
    }

    [Fact(DisplayName = "Navigation with TickerMode")]
    public void NavigationWithTickerMode()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(
            home: new TickerWidget(),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/test"] = (BuildContext context) => new Text("hello"),
            }));
        Assert.Equal(1, tester.Binding.TransientCallbackCount);
        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/test");
        Assert.Equal(2, tester.Binding.TransientCallbackCount);
        tester.Pump();
        Assert.Equal(2, tester.Binding.TransientCallbackCount);
        tester.Pump(TimeSpan.FromSeconds(5));
        Assert.Equal(0, tester.Binding.TransientCallbackCount);
        tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        Assert.Equal(1, tester.Binding.TransientCallbackCount);
        tester.Pump();
        Assert.Equal(2, tester.Binding.TransientCallbackCount);
        tester.Pump(TimeSpan.FromSeconds(5));
        Assert.Equal(1, tester.Binding.TransientCallbackCount);
    }

    [Fact(DisplayName = "SingleTickerProviderStateMixin can handle not being used")]
    public void SingleTickerProviderStateMixinCanHandleNotBeingUsed()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget widget = new BoringTickerTest();
        widget.ToString();

        tester.PumpWidget(widget);
        tester.PumpWidget(new Container());
    }

    [DebugOnlyFact(DisplayName =
        "TickerProviderStateMixin assertion control test SingleTickerProviderStateMixin create multiple tickers")]
    public void SingleTickerProviderStateMixinCreateMultipleTickers()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget widget = new SingleTickerCreateMultipleTicker();
        tester.PumpWidget(widget);
        var exception = (FlutterError)tester.TakeException()!;
        var error = (FlutterError)exception;
        Assert.Equal(3, error.Diagnostics.Count);
        Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[2].Level);
        Assert.Equal(
            "If a State is used for multiple AnimationController objects, or\n"
                + "if it is passed to other objects and those objects might use it\n"
                + "more than one time in total, then instead of mixing in a\n"
                + "SingleTickerProviderStateMixin, use a regular\n"
                + "TickerProviderStateMixin.\n",
            FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[2].ToStringDeep()));
        Assert.Equal(
            "FlutterError\n"
                + "   _SingleTickerCreateMultipleTickerState is a\n"
                + "   SingleTickerProviderStateMixin but multiple tickers were created.\n"
                + "   A SingleTickerProviderStateMixin can only be used as a\n"
                + "   TickerProvider once.\n"
                + "   If a State is used for multiple AnimationController objects, or\n"
                + "   if it is passed to other objects and those objects might use it\n"
                + "   more than one time in total, then instead of mixing in a\n"
                + "   SingleTickerProviderStateMixin, use a regular\n"
                + "   TickerProviderStateMixin.\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
    }

    [DebugOnlyFact(DisplayName =
        "TickerProviderStateMixin assertion control test SingleTickerProviderStateMixin dispose while active")]
    public void SingleTickerProviderStateMixinDisposeWhileActive()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<SingleTickerTestState>(null);
        Widget widget = new SingleTickerTest(key: key);
        tester.PumpWidget(widget);
        FlutterError? error = null;
        key.CurrentState!.Controller.Repeat();
        try
        {
            key.CurrentState!.Dispose();
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Equal(4, error!.Diagnostics.Count);
            Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[2].Level);
            Assert.Equal(
                "Tickers used by AnimationControllers should be disposed by\n"
                    + "calling dispose() on the AnimationController itself. Otherwise,\n"
                    + "the ticker will leak.\n",
                error.Diagnostics[2].ToStringDeep());
            Assert.IsAssignableFrom<DiagnosticsProperty<Ticker>>(error.Diagnostics[3]);
            Assert.Equal(
                "FlutterError\n"
                    + "   SingleTickerTestState#00000(ticker active) was disposed with an\n"
                    + "   active Ticker.\n"
                    + "   _SingleTickerTestState created a Ticker via its\n"
                    + "   SingleTickerProviderStateMixin, but at the time dispose() was\n"
                    + "   called on the mixin, that Ticker was still active. The Ticker\n"
                    + "   must be disposed before calling super.dispose().\n"
                    + "   Tickers used by AnimationControllers should be disposed by\n"
                    + "   calling dispose() on the AnimationController itself. Otherwise,\n"
                    + "   the ticker will leak.\n"
                    + "   The offending ticker was:\n"
                    + "     Ticker(created by SingleTickerTestState#00000)\n"
                    + "     The stack trace when the Ticker was actually created was:",
                FrameworkDartTester.IgnoringHashCodes(string.Join("\n", error.ToStringDeep().Split("\n").Take(13))));
            key.CurrentState!.Controller.Stop();
        }
    }

    [DebugOnlyFact(DisplayName =
        "TickerProviderStateMixin assertion control test SingleTickerProviderStateMixin dispose while active")]
    public void TickerProviderStateMixinAssertionControlTestSingleTickerProviderStateMixinDispos()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<SingleTickerTestState>(null);
        Widget widget = new SingleTickerTest(key: key);
        tester.PumpWidget(widget);
        FlutterError? error = null;
        key.CurrentState!.Controller.Repeat();
        try
        {
            key.CurrentState!.Dispose();
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Equal(4, error!.Diagnostics.Count);
            Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[2].Level);
            Assert.Equal(
                "Tickers used by AnimationControllers should be disposed by\n"
                    + "calling dispose() on the AnimationController itself. Otherwise,\n"
                    + "the ticker will leak.\n",
                error.Diagnostics[2].ToStringDeep());
            Assert.IsAssignableFrom<DiagnosticsProperty<Ticker>>(error.Diagnostics[3]);
            Assert.Equal(
                "FlutterError\n"
                    + "   SingleTickerTestState#00000(ticker active) was disposed with an\n"
                    + "   active Ticker.\n"
                    + "   _SingleTickerTestState created a Ticker via its\n"
                    + "   SingleTickerProviderStateMixin, but at the time dispose() was\n"
                    + "   called on the mixin, that Ticker was still active. The Ticker\n"
                    + "   must be disposed before calling super.dispose().\n"
                    + "   Tickers used by AnimationControllers should be disposed by\n"
                    + "   calling dispose() on the AnimationController itself. Otherwise,\n"
                    + "   the ticker will leak.\n"
                    + "   The offending ticker was:\n"
                    + "     Ticker(created by SingleTickerTestState#00000)\n"
                    + "     The stack trace when the Ticker was actually created was:",
                FrameworkDartTester.IgnoringHashCodes(string.Join("\n", error.ToStringDeep().Split("\n").Take(13))));
            key.CurrentState!.Controller.Stop();
        }
    }

    [DebugOnlyFact(DisplayName =
        "TickerProviderStateMixin assertion control test TickerProviderStateMixin dispose while any ticker is active")]
    public void TickerProviderStateMixinDisposeWhileAnyTickerIsActive()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<MultipleTickerTestState>(null);
        Widget widget = new MultipleTickerTest(key: key);
        tester.PumpWidget(widget);
        FlutterError? error = null;
        key.CurrentState!.Controllers[0].Repeat();
        try
        {
            key.CurrentState!.Dispose();
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Equal(4, error!.Diagnostics.Count);
            Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[2].Level);
            Assert.Equal(
                "Tickers used by AnimationControllers should be disposed by\n"
                    + "calling dispose() on the AnimationController itself. Otherwise,\n"
                    + "the ticker will leak.\n",
                error.Diagnostics[2].ToStringDeep());
            Assert.IsAssignableFrom<DiagnosticsProperty<Ticker>>(error.Diagnostics[3]);
            Assert.Equal(
                "FlutterError\n"
                    + "   MultipleTickerTestState#00000(tickers: tracking 2 tickers) was\n"
                    + "   disposed with an active Ticker.\n"
                    + "   _MultipleTickerTestState created a Ticker via its\n"
                    + "   TickerProviderStateMixin, but at the time dispose() was called on\n"
                    + "   the mixin, that Ticker was still active. All Tickers must be\n"
                    + "   disposed before calling super.dispose().\n"
                    + "   Tickers used by AnimationControllers should be disposed by\n"
                    + "   calling dispose() on the AnimationController itself. Otherwise,\n"
                    + "   the ticker will leak.\n"
                    + "   The offending ticker was:\n"
                    + "     _WidgetTicker(created by MultipleTickerTestState#00000)",
                FrameworkDartTester.IgnoringHashCodes(string.Join("\n", error.ToStringDeep().Split("\n").Take(12))));
            key.CurrentState!.Controllers[0].Stop();
        }
    }

    [Fact(DisplayName = "SingleTickerProviderStateMixin does not call State.toString")]
    public void SingleTickerProviderStateMixinDoesNotCallStateToString()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new SingleTickerTest());
        Assert.Equal(0, tester.State<SingleTickerTestState>(Find.ByType<SingleTickerTest>()).ToStringCount);
    }

    [Fact(DisplayName = "TickerProviderStateMixin does not call State.toString")]
    public void TickerProviderStateMixinDoesNotCallStateToString()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MultipleTickerTest());
        Assert.Equal(0, tester.State<MultipleTickerTestState>(Find.ByType<MultipleTickerTest>()).ToStringCount);
    }

    [Fact(DisplayName = "SingleTickerProviderStateMixin does not throw error for late controller member")]
    public void SingleTickerProviderStateMixinDoesNotThrowErrorForLateControllerMember()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new LateDisposeSingle());
        tester.PumpWidget(SizedBox.Shrink());
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "TickerProviderStateMixin does not throw error for late controller member")]
    public void TickerProviderStateMixinDoesNotThrowErrorForLateControllerMember()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new LateDispose());
        tester.PumpWidget(SizedBox.Shrink());
        Assert.Null(tester.TakeException());
    }

    private sealed class BoringTickerTest : StatefulWidget
    {
        public BoringTickerTest(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new BoringTickerTestState();
    }

    private sealed class BoringTickerTestState : State<BoringTickerTest>
    {
        public override Widget Build(BuildContext context) => new Container();
    }

    private sealed class SingleTickerTest : StatefulWidget
    {
        public SingleTickerTest(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new SingleTickerTestState();
    }

    private sealed class SingleTickerTestState : State<SingleTickerTest>
    {
        public AnimationController Controller { get; set; } = null!;

        public int ToStringCount { get; set; } = 0;

        public override void InitState()
        {
            base.InitState();
            Controller = new AnimationController(vsync: this, duration: TimeSpan.FromSeconds(100));
        }

        public override Widget Build(BuildContext context)
        {
            return new Container();
        }

        public override string ToString(DiagnosticLevel minLevel = DiagnosticLevel.Info)
        {
            ToStringCount += 1;
            return base.ToString(minLevel: minLevel);
        }
    }

    private sealed class MultipleTickerTest : StatefulWidget
    {
        public MultipleTickerTest(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new MultipleTickerTestState();
    }

    private sealed class MultipleTickerTestState : State<MultipleTickerTest>
    {
        public List<AnimationController> Controllers { get; set; } = [];

        public int ToStringCount { get; set; } = 0;

        public override void InitState()
        {
            base.InitState();
            var duration = TimeSpan.FromSeconds(100);
            Controllers.Add(new AnimationController(vsync: this, duration: duration));
            Controllers.Add(new AnimationController(vsync: this, duration: duration));
        }

        public override Widget Build(BuildContext context)
        {
            return new Container();
        }

        public override string ToString(DiagnosticLevel minLevel = DiagnosticLevel.Info)
        {
            ToStringCount += 1;
            return base.ToString(minLevel: minLevel);
        }
    }

    private sealed class SingleTickerCreateMultipleTicker : StatefulWidget
    {
        public SingleTickerCreateMultipleTicker()
        {
        }

        public override State CreateState() => new SingleTickerCreateMultipleTickerState();
    }

    private sealed class SingleTickerCreateMultipleTickerState : State<SingleTickerCreateMultipleTicker>
    {
        public override void InitState()
        {
            base.InitState();
            new AnimationController(duration: TimeSpan.FromSeconds(5), vsync: this);
            new AnimationController(duration: TimeSpan.FromSeconds(6), vsync: this);
        }

        public override Widget Build(BuildContext context)
        {
            return new Container();
        }
    }

    private sealed class TickerWidget : StatefulWidget
    {
        public TickerWidget()
        {
        }

        public override State CreateState() => new TickerWidgetState();
    }

    private sealed class TickerWidgetState : State<TickerWidget>
    {
        private AnimationController _controller = null!;

        public override void InitState()
        {
            base.InitState();
            _controller = DartMatchers.Also(
                new AnimationController(vsync: this, duration: TimeSpan.FromSeconds(1)),
                it =>
                {
                    it.Repeat();
                });
        }

        public override void Dispose()
        {
            _controller.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new Container();
        }
    }

    private sealed class LateDispose : StatefulWidget
    {
        public LateDispose()
        {
        }

        public override State CreateState() => new LateDisposeState();
    }

    private sealed class LateDisposeState : State<LateDispose>
    {
        private AnimationController _controller { get => field ??= new AnimationController(vsync: this); set; } = null!;

        public override void Dispose()
        {
            _controller.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new Container();
        }
    }

    private sealed class LateDisposeSingle : StatefulWidget
    {
        public LateDisposeSingle()
        {
        }

        public override State CreateState() => new LateDisposeSingleState();
    }

    private sealed class LateDisposeSingleState : State<LateDisposeSingle>
    {
        private AnimationController _controller { get => field ??= new AnimationController(vsync: this); set; } = null!;

        public override void Dispose()
        {
            _controller.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new Container();
        }
    }
}
