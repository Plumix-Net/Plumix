using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialCheckbox = Plumix.Material.Checkbox;
using MaterialSlider = Plumix.Material.Slider;
using MaterialTextField = Plumix.Material.TextField;

namespace Plumix.Tests;

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_debugger_test.dart

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsDebuggerDartParityTests
{
    private static Widget Host(Widget child, Key? key = null, TextStyle? labelStyle = null) => new Directionality(
        textDirection: TextDirection.Ltr,
        child: new SemanticsDebugger(child: child, key: key, labelStyle: labelStyle));

    [Fact]
    public void SchedulesAFrame()
    {
        using var tester = new FrameworkDartTester();
        // Dart's child is empty: its test starts from a text message, whose removal is a semantics update.
        tester.PumpWidget(new SemanticsDebugger(
            child: new Semantics(label: "label", textDirection: TextDirection.Ltr)));
        Assert.True(SchedulerBinding.Instance.HasScheduledFrame);
    }

    [Fact]
    public void SmokeTest()
    {
        using var tester = new FrameworkDartTester();
        Widget Content() => new Stack(children:
        [
            new Semantics(),
            new Semantics(container: true),
            new Semantics(label: "label", textDirection: TextDirection.Ltr),
        ]);
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: Content()));
        tester.PumpWidget(Host(Content()));
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact]
    public void DrawsAPersistentColorBasedOnStructure()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(Host(new Stack(children:
        [
            new Semantics(container: true, child: new Semantics(container: true)),
        ])));
        tester.Pump();
        PaintAssert.Paints(
            Find.ByType<SemanticsDebugger>(),
            PaintPattern.Paints.Rect().Rect(color: new Color(0xFFF866FF)));
    }

    [Fact]
    public void ReparentsSubtree()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<State>("moved");
        Semantics Label(string label) => new(label: label, textDirection: TextDirection.Ltr);
        Positioned Moved() => new(
            key: key, left: 0.0, top: 0.0, width: 100.0, height: 100.0, child: Label("label2"));

        tester.PumpWidget(Host(new Stack(children: [Label("label1"), Moved()])));
        tester.PumpWidget(Host(new Stack(children:
        [
            Label("label1"),
            new Semantics(container: true, child: new Stack(children: [Moved(), Label("label3")])),
        ])));
        tester.PumpWidget(Host(new Stack(children:
        [
            Label("label1"),
            new Semantics(
                container: true,
                child: new Stack(children: [Moved(), Label("label3"), Label("label4")])),
        ])));
        Assert.Null(tester.TakeException());
    }

    [Fact]
    public void Interaction()
    {
        using var tester = new FrameworkDartTester();
        var log = new List<string>();
        tester.PumpWidget(Host(new ListView(children:
        [
            new TestButton(new Text("TOP"), onPressed: () => log.Add("top")),
            new TestButton(new Text("BOTTOM"), onPressed: () => log.Add("bottom")),
        ])));

        tester.Tap(Find.Text("TOP"));
        Assert.Equal(["top"], log);
        log.Clear();
        tester.Tap(Find.Text("BOTTOM"));
        Assert.Equal(["bottom"], log);
    }

    [Fact]
    public void InteractionSkipsExcludedSemantics()
    {
        using var tester = new FrameworkDartTester();
        var log = new List<string>();
        tester.PumpWidget(Host(new ListView(children:
        [
            new TestButton(new Text("TOP"), onPressed: () => log.Add("top")),
            new ExcludeSemantics(child: new TestButton(new Text("BOTTOM"), onPressed: () => log.Add("bottom"))),
        ])));

        tester.Tap(Find.Text("TOP"));
        Assert.Equal(["top"], log);
        log.Clear();
        tester.Tap(Find.Text("BOTTOM"));
        Assert.Empty(log);
    }

    [Fact]
    public void Scroll()
    {
        using var tester = new FrameworkDartTester();
        var childKey = new UniqueKey();
        tester.PumpWidget(Host(new ListView(children:
        [
            new Container(key: childKey, height: 5000.0, color: new Color(0xFF4CAF50)),
        ])));
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByKey(childKey)).Dy);

        void Fling(Offset offset, double expected)
        {
            tester.Fling(Find.ByType<ListView>(), offset, 200.0);
            tester.Pump();
            Assert.Equal(expected, tester.GetTopLeft(Find.ByKey(childKey)).Dy);
        }

        Fling(new Offset(0.0, -200.0), -480.0);
        Fling(new Offset(200.0, 0.0), -480.0);
        Fling(new Offset(-200.0, 0.0), -480.0);
        Fling(new Offset(0.0, 200.0), 0.0);
    }

    [Fact]
    public void LongPress()
    {
        using var tester = new FrameworkDartTester();
        int longPresses = 0;
        tester.PumpWidget(Host(new GestureDetector(
            onLongPress: () => longPresses++,
            child: new Text("target", textDirection: TextDirection.Ltr))));
        tester.LongPress(Find.Text("target"));
        Assert.Equal(1, longPresses);
    }

    [Fact]
    public void Slider()
    {
        using var tester = new FrameworkDartTester();
        double value = 0.5;
        tester.PumpWidget(new Plumix.Material.MaterialApp(home: new SemanticsDebugger(
            child: new global::Plumix.Material.Material(child: new Center(child: new MaterialSlider(
                value: value,
                onChanged: newValue => value = newValue))))));

        tester.Fling(Find.ByType<MaterialSlider>(), new Offset(-100.0, 0.0), 2000.0);
        // Android's step is 5 %, iOS' is 10 %.
        Assert.Equal(0.45, value, 6);
    }

    [Fact]
    public void Checkbox()
    {
        using var tester = new FrameworkDartTester();
        var top = new UniqueKey();
        var bottom = new UniqueKey();
        bool? valueTop = false;
        tester.PumpWidget(Host(new global::Plumix.Material.Material(child: new ListView(children:
        [
            new MaterialCheckbox(value: valueTop, onChanged: newValue => valueTop = newValue, key: top),
            new MaterialCheckbox(value: false, onChanged: null, key: bottom),
        ]))));

        tester.Tap(Find.ByKey(top));
        Assert.True(valueTop);
        valueTop = false;
        tester.Tap(Find.ByKey(bottom));
        Assert.False(valueTop);
    }

    [DebugOnlyFact]
    public void CheckboxMessage()
    {
        using var tester = new FrameworkDartTester();
        Key[] keys = [new UniqueKey(), new UniqueKey(), new UniqueKey(), new UniqueKey()];
        var debugger = new UniqueKey();
        Semantics Box(int index, bool value, bool enabled) => new(
            container: true,
            key: keys[index],
            child: new MaterialCheckbox(value: value, onChanged: enabled ? _ => { } : null));

        tester.PumpWidget(Host(
            new global::Plumix.Material.Material(child: new ListView(children:
            [
                Box(0, true, true),
                Box(1, false, true),
                Box(2, true, false),
                Box(3, false, false),
            ])),
            key: debugger));

        Assert.Equal("checked", Message(tester, keys[0]));
        Assert.Equal("unchecked", Message(tester, keys[1]));
        Assert.Equal("checked; disabled", Message(tester, keys[2]));
        Assert.Equal("unchecked; disabled", Message(tester, keys[3]));
    }

    [DebugOnlyTheory]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void IgnoresDuplicatedLabelAndTooltipOnAndroid(TargetPlatform platform)
    {
        TargetPlatform? previous = PlatformDefaults.DebugDefaultTargetPlatform;
        PlatformDefaults.DebugDefaultTargetPlatform = platform;
        try
        {
            using var tester = new FrameworkDartTester();
            var child = new UniqueKey();
            tester.PumpWidget(Host(new Semantics(container: true, key: child, label: "text", tooltip: "text")));
            Assert.Equal(platform == TargetPlatform.Android ? "text" : "text\ntext", Message(tester, child));
        }
        finally
        {
            PlatformDefaults.DebugDefaultTargetPlatform = previous;
        }
    }

    [DebugOnlyFact]
    public void TextField()
    {
        using var tester = new FrameworkDartTester();
        var textField = new UniqueKey();
        tester.PumpWidget(new Plumix.Material.MaterialApp(home: new global::Plumix.Material.Material(
            child: new SemanticsDebugger(child: new MaterialTextField(key: textField)))));
        SemanticsNode node = tester
            .RenderObjectList<RenderObject>(Find.Descendant(
                of: Find.ByKey(textField),
                matching: Find.BySubtype<Widget>(),
                matchRoot: true))
            .Select(renderObject => renderObject.DebugSemantics)
            .First(node => node?.GetSemanticsData().Flags.HasFlag(SemanticsFlags.IsTextField) == true)!;
        Assert.Contains("textfield", SemanticsDebuggerPainter.GetMessage(node));
    }

    [Fact]
    public void LabelStyleIsUsedInThePainter()
    {
        using var tester = new FrameworkDartTester();
        var labelStyle = new TextStyle(Color: new Color(0xFFFFC107));
        tester.PumpWidget(Host(
            new Semantics(label: "label", textDirection: TextDirection.Ltr),
            labelStyle: labelStyle));
        var paint = tester.FirstWidget<CustomPaint>(
            Find.Descendant(of: Find.ByType<SemanticsDebugger>(), matching: Find.ByType<CustomPaint>()));
        Assert.Same(labelStyle, Assert.IsType<SemanticsDebuggerPainter>(paint.ForegroundPainter).LabelStyle);
    }

    [DebugOnlyFact]
    public void LabelForRtl()
    {
        using var tester = new FrameworkDartTester();
        var label = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new SemanticsDebugger(
                child: new Semantics(label: "ملصق", textDirection: TextDirection.Rtl, key: label))));
        Assert.Equal("\u2067ملصق\u2069", Message(tester, label));
    }

    // Regression test for https://github.com/flutter/flutter/issues/147665.
    [Fact]
    public void TurnsOnSemantics()
    {
        using var tester = new FrameworkDartTester(semanticsEnabled: false);
        Assert.False(SemanticsBinding.Instance.SemanticsEnabled);
        tester.PumpWidget(Host(new Semantics(label: "Hello World")));
        Assert.True(SemanticsBinding.Instance.SemanticsEnabled);
    }

    // WidgetsApp.showSemanticsDebugger.
    [Fact]
    public void WidgetsAppShowsTheDebugger()
    {
        using var tester = new FrameworkDartTester();
        Widget App(bool show) => new WidgetsApp(
            color: new Color(0xFF000000),
            showSemanticsDebugger: show,
            builder: (_, _) => new SizedBox());
        tester.PumpWidget(App(false));
        Finds.Nothing(Find.ByType<SemanticsDebugger>());
        tester.PumpWidget(App(true));
        Finds.OneWidget(Find.ByType<SemanticsDebugger>());
    }

    private static string Message(FrameworkDartTester tester, Key widgetKey) =>
        SemanticsDebuggerPainter.GetMessage(
            tester.RenderObject<RenderObject>(Find.ByKey(widgetKey)).DebugSemantics!);
}
