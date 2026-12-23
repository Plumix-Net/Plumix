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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_debugger_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsDebuggerUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Color Green = new Color(0xFF4CAF50);

    [Fact(DisplayName = "SemanticsDebugger will schedule a frame")]
    public void SemanticsDebuggerWillScheduleAFrame()
    {
        using FrameworkDartTester tester = CreateTester();
        // The binding shows its pre-test message before the body of a Dart test runs.
        tester.PumpWidget(new Text("Test starting...", textDirection: TextDirection.Ltr));
        tester.PumpWidget(new SemanticsDebugger(child: new Container()));

        Assert.True(tester.Binding.HasScheduledFrame);
    }

    [Fact(DisplayName = "SemanticsDebugger smoke test")]
    public void SemanticsDebuggerSmokeTest()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a smoketest to verify that adding a debugger doesn't crash.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    new Semantics(),
                    new Semantics(container: true),
                    new Semantics(label: "label", textDirection: TextDirection.Ltr),
                ])));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SemanticsDebugger(child: new Stack(
                children:
                [
                    new Semantics(),
                    new Semantics(container: true),
                    new Semantics(label: "label", textDirection: TextDirection.Ltr),
                ]))));

        Assert.True(true);
    }

    [Fact(DisplayName = "SemanticsDebugger interaction test")]
    public void SemanticsDebuggerInteractionTest()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SemanticsDebugger(child: new ListView(
                children:
                [
                    new TestButton(onPressed: () => log.Add("top"), child: new Text("TOP")),
                    new TestButton(onPressed: () => log.Add("bottom"), child: new Text("BOTTOM")),
                ]))));

        tester.Tap(Find.Text("TOP"));
        // hitting the debugger
        Assert.Equal((string[])["top"], log);
        log.Clear();

        tester.Tap(Find.Text("BOTTOM"));
        // hitting the debugger
        Assert.Equal((string[])["bottom"], log);
        log.Clear();
    }

    [Fact(DisplayName = "SemanticsDebugger interaction test - negative")]
    public void SemanticsDebuggerInteractionTestNegative()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SemanticsDebugger(child: new ListView(
                children:
                [
                    new TestButton(
                        onPressed: () => log.Add("top"),
                        child: new Text("TOP", textDirection: TextDirection.Ltr)),
                    new ExcludeSemantics(child: new TestButton(
                        onPressed: () => log.Add("bottom"),
                        child: new Text("BOTTOM", textDirection: TextDirection.Ltr))),
                ]))));

        tester.Tap(Find.Text("TOP"));
        // hitting the debugger
        Assert.Equal((string[])["top"], log);
        log.Clear();

        tester.Tap(Find.Text("BOTTOM"));
        // hitting the debugger
        Assert.Equal((string[])[], log);
        log.Clear();
    }

    [Fact(DisplayName = "SemanticsDebugger scroll test")]
    public void SemanticsDebuggerScrollTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Key childKey = new UniqueKey();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SemanticsDebugger(child: new ListView(
                children: [new Container(key: childKey, height: 5000.0, color: Green)]))));

        Assert.Equal(0.0, tester.GetTopLeft(Find.ByKey(childKey)).Dy);

        tester.Fling(Find.ByType<ListView>(), new Offset(0.0, -200.0), 200.0);
        // hitting the debugger);
        tester.Pump();

        Assert.Equal(-480.0, tester.GetTopLeft(Find.ByKey(childKey)).Dy);

        tester.Fling(Find.ByType<ListView>(), new Offset(200.0, 0.0), 200.0);
        // hitting the debugger);
        tester.Pump();

        Assert.Equal(-480.0, tester.GetTopLeft(Find.ByKey(childKey)).Dy);

        tester.Fling(Find.ByType<ListView>(), new Offset(-200.0, 0.0), 200.0);
        // hitting the debugger);
        tester.Pump();

        Assert.Equal(-480.0, tester.GetTopLeft(Find.ByKey(childKey)).Dy);

        tester.Fling(Find.ByType<ListView>(), new Offset(0.0, 200.0), 200.0);
        // hitting the debugger);
        tester.Pump();

        Assert.Equal(0.0, tester.GetTopLeft(Find.ByKey(childKey)).Dy);
    }

    [Fact(DisplayName = "SemanticsDebugger slider")]
    public void SemanticsDebuggerSlider()
    {
        using FrameworkDartTester tester = CreateTester();
        double value = 0.5;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SemanticsDebugger(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: MediaQueryData.FromView(tester.View),
                    child: new Center(child: new TestSlider(
                        value: value,
                        onChanged: newValue => value = newValue)))))));

        // The fling below must be such that the velocity estimation examines an
        // offset greater than the kTouchSlop. Too slow or too short a distance, and
        // it won't trigger. The actual distance moved doesn't matter since this is
        // interpreted as a gesture by the semantics debugger and sent to the widget
        // as a semantic action that always moves by 10% of the complete track.
        tester.Fling(Find.ByType<TestSlider>(), new Offset(-100.0, 0.0), 2000.0);
        // hitting the debugger
        Assert.Equal(0.4, value);
    }

    [Fact(DisplayName = "SemanticsDebugger checkbox")]
    public void SemanticsDebuggerCheckbox()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyTop = new UniqueKey();
        Key keyBottom = new UniqueKey();

        bool? valueTop = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SemanticsDebugger(child: new ListView(
                children:
                [
                    new TestCheckbox(key: keyTop, value: valueTop, onChanged: newValue => valueTop = newValue),
                    new TestCheckbox(key: keyBottom, value: false, onChanged: null),
                ]))));

        tester.Tap(Find.ByKey(keyTop));
        // hitting the debugger
        Assert.True(valueTop);
        valueTop = false;
        Assert.False(valueTop);

        tester.Tap(Find.ByKey(keyBottom));
        // hitting the debugger
        Assert.False(valueTop);
    }

    [DebugOnlyFact(DisplayName = "SemanticsDebugger checkbox message")]
    public void SemanticsDebuggerCheckboxMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        Key checkbox = new UniqueKey();
        Key checkboxUnchecked = new UniqueKey();
        Key checkboxDisabled = new UniqueKey();
        Key checkboxDisabledUnchecked = new UniqueKey();
        Key debugger = new UniqueKey();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new SemanticsDebugger(
                key: debugger,
                child: new ListView(
                    children:
                    [
                        new Semantics(
                            container: true,
                            key: checkbox,
                            child: new TestCheckbox(value: true, onChanged: _ => { })),
                        new Semantics(
                            container: true,
                            key: checkboxUnchecked,
                            child: new TestCheckbox(value: false, onChanged: _ => { })),
                        new Semantics(
                            container: true,
                            key: checkboxDisabled,
                            child: new TestCheckbox(value: true, onChanged: null)),
                        new Semantics(
                            container: true,
                            key: checkboxDisabledUnchecked,
                            child: new TestCheckbox(value: false, onChanged: null)),
                    ]))));

        Assert.Equal(
            "checked",
            GetMessageShownInSemanticsDebugger(widgetKey: checkbox, debuggerKey: debugger, tester: tester));
        Assert.Equal(
            "unchecked",
            GetMessageShownInSemanticsDebugger(widgetKey: checkboxUnchecked, debuggerKey: debugger, tester: tester));
        Assert.Equal(
            "checked; disabled",
            GetMessageShownInSemanticsDebugger(widgetKey: checkboxDisabled, debuggerKey: debugger, tester: tester));
        Assert.Equal(
            "unchecked; disabled",
            GetMessageShownInSemanticsDebugger(
                widgetKey: checkboxDisabledUnchecked,
                debuggerKey: debugger,
                tester: tester));
    }

    [DebugOnlyFact(DisplayName = "SemanticsDebugger textfield")]
    public void SemanticsDebuggerTextfield()
    {
        using FrameworkDartTester tester = CreateTester();
        var textField = new UniqueKey();
        var debugger = new UniqueKey();

        tester.PumpWidget(new TestWidgetsApp(home: new SemanticsDebugger(
            key: debugger,
            child: new TestTextField(key: textField))));

        object semanticsDebuggerPainter = GetSemanticsDebuggerPainter(debuggerKey: debugger, tester: tester);
        RenderObject renderTextfield = tester.RenderObject<RenderObject>(Find.ByKey(textField));

        string message = SemanticsDebuggerPainter.GetMessage(renderTextfield.DebugSemantics!);
        Assert.Contains("textfield", message);
    }

    private static string GetMessageShownInSemanticsDebugger(
        Key widgetKey,
        Key debuggerKey,
        FrameworkDartTester tester)
    {
        object semanticsDebuggerPainter = GetSemanticsDebuggerPainter(debuggerKey: debuggerKey, tester: tester);
        // ignore: avoid_dynamic_calls
        return SemanticsDebuggerPainter.GetMessage(
            tester.RenderObject<RenderObject>(Find.ByKey(widgetKey)).DebugSemantics!);
    }

    private static object GetSemanticsDebuggerPainter(Key debuggerKey, FrameworkDartTester tester)
    {
        var customPaint = (CustomPaint)tester.WidgetList<Widget>(Find.Descendant(
            of: Find.ByKey(debuggerKey),
            matching: Find.ByType<CustomPaint>())).First();
        object semanticsDebuggerPainter = customPaint.ForegroundPainter!;
        Assert.Equal("SemanticsDebuggerPainter", semanticsDebuggerPainter.GetType().Name);
        return semanticsDebuggerPainter;
    }
}
