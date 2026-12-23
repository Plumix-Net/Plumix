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

// Dart parity source: flutter/packages/flutter/test/widgets/async_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AsyncUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Widget SnapshotText(BuildContext context, AsyncSnapshot<string> snapshot)
    {
        return new Text(snapshot.ToString(), textDirection: TextDirection.Ltr);
    }

    [Fact(DisplayName = "AsyncSnapshot requiring data preserves the stackTrace")]
    public void RequiringDataPreservesTheStackTrace()
    {
        string originalStackTrace = Environment.StackTrace;

        try
        {
            _ = AsyncSnapshot<string>.WithError(ConnectionState.Done, new Exception(), originalStackTrace).RequireData;
            Assert.Fail("requireData did not throw");
        }
        catch (Exception error)
        {
            // A C# throw prepends its own frames to the preserved ones.
            Assert.Contains(originalStackTrace, error.StackTrace);
        }
    }

    [Fact(DisplayName = "AsyncSnapshot requiring data succeeds if data is present")]
    public void RequiringDataSucceedsIfDataIsPresent()
    {
        Assert.Equal("hello", AsyncSnapshot<string>.WithData(ConnectionState.Done, "hello").RequireData);
    }

    [Fact(DisplayName = "AsyncSnapshot requiring data fails if there is an error")]
    public void RequiringDataFailsIfThereIsAnError()
    {
        Assert.ThrowsAny<Exception>(() => AsyncSnapshot<string>.WithError(
            ConnectionState.Done,
            new DartStreamError("error", null)).RequireData);
    }

    [Fact(DisplayName = "AsyncSnapshot requiring data fails if snapshot has neither data nor error")]
    public void RequiringDataFailsIfSnapshotHasNeitherDataNorError()
    {
        Assert.ThrowsAny<InvalidOperationException>(() => AsyncSnapshot<string>.Nothing().RequireData);
    }

    [Fact(DisplayName = "AsyncSnapshot AsyncSnapshot basic constructors")]
    public void AsyncSnapshotBasicConstructors()
    {
        Assert.Equal(ConnectionState.None, AsyncSnapshot<int?>.Nothing().ConnectionState);
        Assert.Null(AsyncSnapshot<int?>.Nothing().Data);
        Assert.Null(AsyncSnapshot<int?>.Nothing().Error);
        Assert.Null(AsyncSnapshot<int?>.Nothing().StackTrace);
        Assert.Equal(ConnectionState.Waiting, AsyncSnapshot<int?>.Waiting().ConnectionState);
        Assert.Null(AsyncSnapshot<int?>.Waiting().Data);
        Assert.Null(AsyncSnapshot<int?>.Waiting().Error);
        Assert.Null(AsyncSnapshot<int?>.Waiting().StackTrace);
    }

    [Fact(DisplayName = "AsyncSnapshot withError uses empty stack trace if no stack trace is specified")]
    public void WithErrorUsesEmptyStackTraceIfNoStackTraceIsSpecified()
    {
        // We need to store the error as a local variable in order for the
        // equality check on the error to be true.
        var error = new Exception();
        Assert.Equal(
            AsyncSnapshot<int>.WithError(ConnectionState.Done, error),
            AsyncSnapshot<int>.WithError(ConnectionState.Done, error));
    }

    [Fact(DisplayName = "Async smoke tests FutureBuilder")]
    public void FutureBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new FutureBuilder<string>(future: Task.FromResult<string>("hello"), builder: SnapshotText));
        EventFiring(tester);
    }

    [Fact(DisplayName = "Async smoke tests StreamBuilder")]
    public void StreamBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new StreamBuilder<string>(
            stream: DartStreams.FromIterable<string>(["hello", "world"]),
            builder: SnapshotText));
        EventFiring(tester);
    }

    [Fact(DisplayName = "Async smoke tests StreamFold")]
    public void StreamFold()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new StringCollector(stream: DartStreams.FromIterable<string>(["hello", "world"])));
        EventFiring(tester);
    }

    [DebugOnlyFact(DisplayName = "FutureBuilder gracefully handles transition from null future")]
    public void GracefullyHandlesTransitionFromNullFuture()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new FutureBuilder<string>(key: key, builder: SnapshotText, future: null));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.none, null, null, null)"));
        var completer = new TaskCompletionSource<string>();
        tester.PumpWidget(new FutureBuilder<string>(key: key, future: completer.Task, builder: SnapshotText));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"));
    }

    [DebugOnlyFact(DisplayName = "FutureBuilder gracefully handles transition to null future")]
    public void GracefullyHandlesTransitionToNullFuture()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        var completer = new TaskCompletionSource<string>();
        tester.PumpWidget(new FutureBuilder<string>(key: key, future: completer.Task, builder: SnapshotText));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"));
        tester.PumpWidget(new FutureBuilder<string>(key: key, builder: SnapshotText, future: null));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.none, null, null, null)"));
        completer.SetResult("hello");
        EventFiring(tester);
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.none, null, null, null)"));
    }

    [DebugOnlyFact(DisplayName = "FutureBuilder gracefully handles transition to other future")]
    public void GracefullyHandlesTransitionToOtherFuture()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        var completerA = new TaskCompletionSource<string>();
        var completerB = new TaskCompletionSource<string>();
        tester.PumpWidget(new FutureBuilder<string>(key: key, future: completerA.Task, builder: SnapshotText));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"));
        tester.PumpWidget(new FutureBuilder<string>(key: key, future: completerB.Task, builder: SnapshotText));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"));
        completerB.SetResult("B");
        completerA.SetResult("A");
        EventFiring(tester);
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.done, B, null, null)"));
    }

    [DebugOnlyFact(DisplayName = "FutureBuilder tracks life-cycle of Future to success")]
    public void TracksLifeCycleOfFutureToSuccess()
    {
        using FrameworkDartTester tester = CreateTester();
        var completer = new TaskCompletionSource<string>();
        tester.PumpWidget(new FutureBuilder<string>(future: completer.Task, builder: SnapshotText));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"));
        completer.SetResult("hello");
        EventFiring(tester);
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.done, hello, null, null)"));
    }

    [DebugOnlyFact(DisplayName = "FutureBuilder tracks life-cycle of Future to error")]
    public void TracksLifeCycleOfFutureToError()
    {
        using FrameworkDartTester tester = CreateTester();
        var completer = new TaskCompletionSource<string>();
        tester.PumpWidget(new FutureBuilder<string>(future: completer.Task, builder: SnapshotText));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"));
        completer.SetException(new DartStreamError("bad", "trace"));
        EventFiring(tester);
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.done, null, bad, trace)"));
    }

    [DebugOnlyFact(DisplayName = "FutureBuilder runs the builder using given initial data")]
    public void RunsTheBuilderUsingGivenInitialData()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new FutureBuilder<string>(key: key, future: null, builder: SnapshotText, initialData: "I"));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.none, I, null, null)"));
    }

    [DebugOnlyFact(DisplayName = "FutureBuilder ignores initialData when reconfiguring")]
    public void IgnoresInitialDataWhenReconfiguring()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new FutureBuilder<string>(key: key, future: null, builder: SnapshotText, initialData: "I"));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.none, I, null, null)"));
        var completer = new TaskCompletionSource<string>();
        tester.PumpWidget(new FutureBuilder<string>(
            key: key,
            future: completer.Task,
            builder: SnapshotText,
            initialData: "Ignored"));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, I, null, null)"));
    }

    [DebugOnlyFact(DisplayName = "FutureBuilder debugRethrowError rethrows caught error")]
    public void DebugRethrowErrorRethrowsCaughtError()
    {
        // Dart's zone handler: an unhandled asynchronous error is an unobserved task exception here.
        object? caughtError = null;
        void OnUnobserved(object? sender, UnobservedTaskExceptionEventArgs args)
        {
            if (args.Exception.InnerException is DartStreamError error)
            {
                caughtError = error.Error;
                args.SetObserved();
            }
        }

        using FrameworkDartTester tester = CreateTester();
        TaskScheduler.UnobservedTaskException += OnUnobserved;
        Plumix.Widgets.FutureBuilder.DebugRethrowError = true;
        try
        {
            var completer = new TaskCompletionSource<string>();
            tester.PumpWidget(
                new FutureBuilder<string>(future: completer.Task, builder: SnapshotText),
                duration: TimeSpan.FromSeconds(1));
            completer.SetException(new DartStreamError("bad", null));
            tester.PumpAndSettle();
            for (int i = 0; i < 10 && caughtError is null; i++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            Assert.Equal("bad", caughtError);
        }
        finally
        {
            Plumix.Widgets.FutureBuilder.DebugRethrowError = false;
            TaskScheduler.UnobservedTaskException -= OnUnobserved;
        }
    }

    [DebugOnlyFact(DisplayName = "StreamBuilder gracefully handles transition from null stream")]
    public void GracefullyHandlesTransitionFromNullStream()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new StreamBuilder<string>(key: key, builder: SnapshotText, stream: null));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.none, null, null, null)"));
        var controller = new StreamController<string>();
        tester.PumpWidget(new StreamBuilder<string>(key: key, stream: controller.Stream, builder: SnapshotText));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"));
    }

    [DebugOnlyFact(DisplayName = "StreamBuilder gracefully handles transition to null stream")]
    public void GracefullyHandlesTransitionToNullStream()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        var controller = new StreamController<string>();
        tester.PumpWidget(new StreamBuilder<string>(key: key, stream: controller.Stream, builder: SnapshotText));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"));
        tester.PumpWidget(new StreamBuilder<string>(key: key, builder: SnapshotText, stream: null));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.none, null, null, null)"));
    }

    [DebugOnlyFact(DisplayName = "StreamBuilder gracefully handles transition to other stream")]
    public void GracefullyHandlesTransitionToOtherStream()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        var controllerA = new StreamController<string>();
        var controllerB = new StreamController<string>();
        tester.PumpWidget(new StreamBuilder<string>(key: key, stream: controllerA.Stream, builder: SnapshotText));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"));
        tester.PumpWidget(new StreamBuilder<string>(key: key, stream: controllerB.Stream, builder: SnapshotText));
        controllerB.Add("B");
        controllerA.Add("A");
        EventFiring(tester);
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.active, B, null, null)"));
    }

    [DebugOnlyFact(DisplayName = "StreamBuilder tracks events and errors of stream until completion")]
    public void TracksEventsAndErrorsOfStreamUntilCompletion()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        var controller = new StreamController<string>();
        tester.PumpWidget(new StreamBuilder<string>(key: key, stream: controller.Stream, builder: SnapshotText));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"));
        controller.Add("1");
        controller.Add("2");
        EventFiring(tester);
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.active, 2, null, null)"));
        controller.Add("3");
        controller.AddError("bad", "trace");
        EventFiring(tester);
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.active, null, bad, trace)"));
        controller.Add("4");
        controller.Close();
        EventFiring(tester);
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.done, 4, null, null)"));
    }

    [DebugOnlyFact(DisplayName = "StreamBuilder runs the builder using given initial data")]
    public void StreamBuilderRunsTheBuilderUsingGivenInitialData()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new StreamController<string>();
        tester.PumpWidget(new StreamBuilder<string>(
            stream: controller.Stream,
            builder: SnapshotText,
            initialData: "I"));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, I, null, null)"));
    }

    [DebugOnlyFact(DisplayName = "StreamBuilder ignores initialData when reconfiguring")]
    public void StreamBuilderIgnoresInitialDataWhenReconfiguring()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new StreamBuilder<string>(key: key, stream: null, builder: SnapshotText, initialData: "I"));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.none, I, null, null)"));
        var controller = new StreamController<string>();
        tester.PumpWidget(new StreamBuilder<string>(
            key: key,
            stream: controller.Stream,
            builder: SnapshotText,
            initialData: "Ignored"));
        Finds.OneWidget(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, I, null, null)"));
    }

    [DebugOnlyFact(DisplayName =
        "FutureBuilder and StreamBuilder behave identically on Stream from Future when completing with data")]
    public void WhenCompletingWithData()
    {
        using FrameworkDartTester tester = CreateTester();
        var completer = new TaskCompletionSource<string>();
        tester.PumpWidget(new Column(
            children:
            [
                new FutureBuilder<string>(future: completer.Task, builder: SnapshotText),
                new StreamBuilder<string>(stream: completer.Task.AsStream(), builder: SnapshotText),
            ]));
        Finds.NWidgets(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"), 2);
        completer.SetResult("hello");
        EventFiring(tester);
        Finds.NWidgets(Find.Text("AsyncSnapshot<String>(ConnectionState.done, hello, null, null)"), 2);
    }

    [DebugOnlyFact(DisplayName =
        "FutureBuilder and StreamBuilder behave identically on Stream from Future when completing with "
        + "error and with empty stack trace")]
    public void WhenCompletingWithErrorAndWithEmptyStackTrace()
    {
        using FrameworkDartTester tester = CreateTester();
        var completer = new TaskCompletionSource<string>();
        tester.PumpWidget(new Column(
            children:
            [
                new FutureBuilder<string>(future: completer.Task, builder: SnapshotText),
                new StreamBuilder<string>(stream: completer.Task.AsStream(), builder: SnapshotText),
            ]));
        Finds.NWidgets(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"), 2);
        completer.SetException(new DartStreamError("bad", string.Empty));
        EventFiring(tester);
        Finds.NWidgets(Find.Text("AsyncSnapshot<String>(ConnectionState.done, null, bad, )"), 2);
    }

    [DebugOnlyFact(DisplayName =
        "FutureBuilder and StreamBuilder behave identically on Stream from Future when completing with "
        + "error and with stack trace")]
    public void WhenCompletingWithErrorAndWithStackTrace()
    {
        using FrameworkDartTester tester = CreateTester();
        var completer = new TaskCompletionSource<string>();
        tester.PumpWidget(new Column(
            children:
            [
                new FutureBuilder<string>(future: completer.Task, builder: SnapshotText),
                new StreamBuilder<string>(stream: completer.Task.AsStream(), builder: SnapshotText),
            ]));
        Finds.NWidgets(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, null, null, null)"), 2);
        completer.SetException(new DartStreamError("bad", "trace"));
        EventFiring(tester);
        Finds.NWidgets(Find.Text("AsyncSnapshot<String>(ConnectionState.done, null, bad, trace)"), 2);
    }

    [DebugOnlyFact(
        DisplayName = "FutureBuilder and StreamBuilder behave identically on Stream from Future when Future is null")]
    public void WhenFutureIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Column(
            children:
            [
                new FutureBuilder<string>(builder: SnapshotText, future: null),
                new StreamBuilder<string>(builder: SnapshotText, stream: null),
            ]));
        Finds.NWidgets(Find.Text("AsyncSnapshot<String>(ConnectionState.none, null, null, null)"), 2);
    }

    [DebugOnlyFact(DisplayName =
        "FutureBuilder and StreamBuilder behave identically on Stream from Future when initialData is used "
        + "with null Future and Stream")]
    public void WhenInitialDataIsUsedWithNullFutureAndStream()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Column(
            children:
            [
                new FutureBuilder<string>(builder: SnapshotText, initialData: "I", future: null),
                new StreamBuilder<string>(builder: SnapshotText, initialData: "I", stream: null),
            ]));
        Finds.NWidgets(Find.Text("AsyncSnapshot<String>(ConnectionState.none, I, null, null)"), 2);
    }

    [DebugOnlyFact(DisplayName =
        "FutureBuilder and StreamBuilder behave identically on Stream from Future when using initialData "
        + "and completing with data")]
    public void WhenUsingInitialDataAndCompletingWithData()
    {
        using FrameworkDartTester tester = CreateTester();
        var completer = new TaskCompletionSource<string>();
        tester.PumpWidget(new Column(
            children:
            [
                new FutureBuilder<string>(future: completer.Task, builder: SnapshotText, initialData: "I"),
                new StreamBuilder<string>(stream: completer.Task.AsStream(), builder: SnapshotText, initialData: "I"),
            ]));
        Finds.NWidgets(Find.Text("AsyncSnapshot<String>(ConnectionState.waiting, I, null, null)"), 2);
        completer.SetResult("hello");
        EventFiring(tester);
        Finds.NWidgets(Find.Text("AsyncSnapshot<String>(ConnectionState.done, hello, null, null)"), 2);
    }

    [Fact(DisplayName = "StreamBuilderBase gracefully handles transition from null stream")]
    public void StreamBuilderBaseGracefullyHandlesTransitionFromNullStream()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new StringCollector(key: key));
        Finds.OneWidget(Find.Text(""));
        var controller = new StreamController<string>();
        tester.PumpWidget(new StringCollector(key: key, stream: controller.Stream));
        Finds.OneWidget(Find.Text("conn"));
    }

    [Fact(DisplayName = "StreamBuilderBase gracefully handles transition to null stream")]
    public void StreamBuilderBaseGracefullyHandlesTransitionToNullStream()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        var controller = new StreamController<string>();
        tester.PumpWidget(new StringCollector(key: key, stream: controller.Stream));
        Finds.OneWidget(Find.Text("conn"));
        tester.PumpWidget(new StringCollector(key: key));
        Finds.OneWidget(Find.Text("conn, disc"));
    }

    [Fact(DisplayName = "StreamBuilderBase gracefully handles transition to other stream")]
    public void StreamBuilderBaseGracefullyHandlesTransitionToOtherStream()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        var controllerA = new StreamController<string>();
        var controllerB = new StreamController<string>();
        tester.PumpWidget(new StringCollector(key: key, stream: controllerA.Stream));
        tester.PumpWidget(new StringCollector(key: key, stream: controllerB.Stream));
        controllerA.Add("A");
        controllerB.Add("B");
        EventFiring(tester);
        Finds.OneWidget(Find.Text("conn, disc, conn, data:B"));
    }

    [Fact(DisplayName = "StreamBuilderBase tracks events and errors until completion")]
    public void TracksEventsAndErrorsUntilCompletion()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        var controller = new StreamController<string>();
        tester.PumpWidget(new StringCollector(key: key, stream: controller.Stream));
        controller.Add("1");
        controller.AddError("bad", "trace");
        controller.Add("2");
        controller.Close();
        EventFiring(tester);
        Finds.OneWidget(Find.Text("conn, data:1, error:bad stackTrace:trace, data:2, done"));
    }

    private static void EventFiring(FrameworkDartTester tester)
    {
        tester.Pump(TimeSpan.Zero);
    }

    private sealed class StringCollector : StreamBuilderBase<string, List<string>>
    {
        public StringCollector(Key? key = null, IObservable<string>? stream = null) : base(key: key, stream: stream)
        {
        }

        public override List<string> Initial() => [];

        public override List<string> AfterConnected(List<string> current) => DartMatchers.Also(
            current,
            it =>
            {
                it.Add("conn");
            });

        public override List<string> AfterData(List<string> current, string data) => DartMatchers.Also(
            current,
            it =>
            {
                it.Add($"data:{data}");
            });

        public override List<string> AfterError(List<string> current, Exception error, string stackTrace) =>
            DartMatchers.Also(
            current,
            it =>
            {
                it.Add($"error:{error} stackTrace:{stackTrace}");
            });

        public override List<string> AfterDone(List<string> current) => DartMatchers.Also(
            current,
            it =>
            {
                it.Add("done");
            });

        public override List<string> AfterDisconnected(List<string> current) => DartMatchers.Also(
            current,
            it =>
            {
                it.Add("disc");
            });

        public override Widget Build(BuildContext context, List<string> currentSummary) => new Text(
            string.Join(", ", currentSummary),
            textDirection: TextDirection.Ltr);
    }
}
