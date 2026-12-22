using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: flutter/packages/flutter/test/widgets/tracking_scroll_controller_test.dart,
// test/widgets/orientation_builder_test.dart, test/widgets/flutter_logo_test.dart,
// test/painting/flutter_logo_test.dart, test/widgets/navigator_test.dart (defaultGenerateInitialRoutes),
// test/widgets/routes_test.dart (withName), test/widgets/widget_state_property_test.dart

[Collection(SchedulerTestCollection.Name)]
public sealed class CoreWidgetGapsDartParityTests
{
    private static Widget Pages(TrackingScrollController controller) => new Directionality(
        textDirection: TextDirection.Ltr,
        child: PageView.Builder(itemBuilder: (_, page) => new ListView(
            controller: controller,
            children: [.. Enumerable.Range(0, 10).Select(
                item => new SizedBox(height: 100.0, child: new Text($"Page{page}-Item{item}")))])));

    [Fact]
    public void TrackingScrollControllerSavesOffset()
    {
        using var tester = new FrameworkDartTester();
        using var controller = new TrackingScrollController();
        tester.PumpWidget(Pages(controller));

        void ExpectVisible(params string[] visible)
        {
            string[] all = ["Page0-Item1", "Page1-Item1", "Page2-Item0", "Page2-Item1"];
            Assert.Equal(visible, all.Where(text => tester.Any(Find.Text(text))));
        }

        ExpectVisible("Page0-Item1");
        controller.JumpTo(110.0);
        tester.PumpAndSettle();
        tester.Fling(Find.Text("Page0-Item1"), new Offset(-100.0, 0.0), 10000.0);
        tester.PumpAndSettle();
        ExpectVisible("Page1-Item1");
        tester.Fling(Find.Text("Page1-Item1"), new Offset(-100.0, 0.0), 10000.0);
        tester.PumpAndSettle();
        ExpectVisible("Page2-Item1");

        tester.PumpWidget(new Text("Another page", textDirection: TextDirection.Ltr));
        Assert.Equal(0.0, controller.InitialScrollOffset);
    }

    [Fact]
    public void TrackingScrollControllerReportsAttachAndDetach()
    {
        using var tester = new FrameworkDartTester();
        int attach = 0;
        int detach = 0;
        using var controller = new TrackingScrollController(onAttach: _ => attach++, onDetach: _ => detach++);
        tester.PumpWidget(Pages(controller));
        tester.PumpAndSettle();
        Assert.Equal((1, 0), (attach, detach));
        tester.PumpWidget(new Container());
        tester.PumpAndSettle();
        Assert.Equal((1, 1), (attach, detach));
    }

    [Fact]
    public void DeviceOrientationBuilderUsesMediaQueryWhileOrientationBuilderUsesConstraints()
    {
        using var tester = new FrameworkDartTester();
        Orientation? layout = null;
        Orientation? device = null;
        Widget Build(Size screen, double width, double height) => new MediaQuery(
            data: new MediaQueryData(Size: screen),
            child: new Center(child: new SizedBox(
                width: width,
                height: height,
                child: new OrientationBuilder(builder: (_, outer) =>
                {
                    layout = outer;
                    return new DeviceOrientationBuilder(builder: (_, inner) =>
                    {
                        device = inner;
                        return new Container();
                    });
                }))));

        tester.PumpWidget(Build(new Size(800.0, 600.0), 100.0, 200.0));
        Assert.Equal((Orientation.Portrait, Orientation.Landscape), (layout, device));
        tester.PumpWidget(Build(new Size(600.0, 800.0), 100.0, 200.0));
        Assert.Equal((Orientation.Portrait, Orientation.Portrait), (layout, device));
        tester.PumpWidget(Build(new Size(600.0, 800.0), 200.0, 100.0));
        Assert.Equal((Orientation.Landscape, Orientation.Portrait), (layout, device));
    }

    [Fact]
    public void OrientationBuildersDoNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        Widget Host(Widget child) => new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: child)));
        tester.PumpWidget(Host(new OrientationBuilder(builder: (_, _) => new Text("X"))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<OrientationBuilder>()));
        tester.PumpWidget(Host(new DeviceOrientationBuilder(builder: (_, _) => new Text("X"))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DeviceOrientationBuilder>()));
    }

    [Fact]
    public void KeyedSubtreeEnsureUniqueKeysForListAndWrap()
    {
        var keyed = new SizedBox(key: new ValueKey<string>("a"));
        KeyedSubtree wrapped = KeyedSubtree.Wrap(keyed, 3);
        Assert.Equal(new ValueKey<object>(keyed.Key!), wrapped.Key);
        Assert.Equal(new ValueKey<object>(3), KeyedSubtree.Wrap(new SizedBox(), 3).Key);
        IReadOnlyList<Widget> list = KeyedSubtree.EnsureUniqueKeysForList([keyed, new SizedBox()]);
        Assert.Equal(2, list.Select(widget => widget.Key).Distinct().Count());
        Assert.Empty(KeyedSubtree.EnsureUniqueKeysForList([]));
    }

    private static readonly FlutterLogoDecoration LogoStart = new(
        textColor: new Color(0xFFD4F144),
        style: FlutterLogoStyle.Stacked,
        margin: EdgeInsets.All(10.0));

    private static readonly FlutterLogoDecoration LogoEnd = new(
        textColor: new Color(0xFF81D4FA),
        style: FlutterLogoStyle.Stacked,
        margin: EdgeInsets.All(10.0));

    [Fact]
    public void FlutterLogoDecorationLerp()
    {
        Assert.Null(FlutterLogoDecoration.Lerp(null, null, 0.5));
        var logo = new FlutterLogoDecoration();
        Assert.Same(logo, FlutterLogoDecoration.Lerp(logo, logo, 0.5));

        FlutterLogoDecoration toNull = FlutterLogoDecoration.Lerp(LogoStart, null, 0.4)!;
        Assert.Equal(LogoStart.TextColor, toNull.TextColor);
        Assert.Equal(LogoStart.Style, toNull.Style);
        Assert.Equal(LogoStart.Margin * 0.4, toNull.Margin);

        FlutterLogoDecoration fromNull = FlutterLogoDecoration.Lerp(null, LogoEnd, 0.6)!;
        Assert.Equal(LogoEnd.TextColor, fromNull.TextColor);
        Assert.Equal(LogoEnd.Margin * 0.6, fromNull.Margin);

        FlutterLogoDecoration half = FlutterLogoDecoration.Lerp(LogoStart, LogoEnd, 0.5)!;
        Assert.Equal(Color.Lerp(LogoStart.TextColor, LogoEnd.TextColor, 0.5), half.TextColor);
        Assert.Equal(LogoEnd.Style, half.Style);
        Assert.Equal(LogoStart.Style, FlutterLogoDecoration.Lerp(LogoStart, LogoEnd, 0.4)!.Style);

        Assert.Equal(LogoStart, Decoration.Lerp(LogoStart, new BoxDecoration(), 0.0));
        Assert.Equal(new BoxDecoration(), Decoration.Lerp(LogoStart, new BoxDecoration(), 1.0));
        Assert.Equal(new BoxDecoration(), Decoration.Lerp(new BoxDecoration(), LogoEnd, 0.0));
        Assert.Equal(LogoEnd, Decoration.Lerp(new BoxDecoration(), LogoEnd, 1.0));
    }

    [DebugOnlyFact]
    public void FlutterLogoDecorationToString()
    {
        Assert.Equal(
            $"FlutterLogoDecoration(textColor: {new Color(0xffd4f144)}, style: stacked)",
            LogoStart.ToString());
        Assert.Equal(
            $"FlutterLogoDecoration(textColor: {new Color(0xff81d4fa)}, style: stacked, transition -1.0:0.5)",
            FlutterLogoDecoration.Lerp(null, LogoEnd, 0.5)!.ToString());
    }

    [Theory]
    [InlineData(FlutterLogoStyle.MarkOnly, false)]
    [InlineData(FlutterLogoStyle.Horizontal, true)]
    [InlineData(FlutterLogoStyle.Stacked, true)]
    public void FlutterLogoPaintsTheMarkAndTheLabel(FlutterLogoStyle style, bool hasLabel)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Center(child: new FlutterLogo(size: 100.0, style: style)));
        Assert.Equal(new Size(100.0, 100.0), tester.GetSize(Find.ByType<FlutterLogo>()));
        IReadOnlyList<CanvasCall> calls = tester.RecordPaint(Find.ByType<FlutterLogo>());
        Assert.Equal(4, calls.Count(call => call.Method == "drawPath"));
        Assert.Equal(1, calls.Count(call => call.Method == "drawRect"));
        Assert.Equal(hasLabel, calls.Any(call => call.Method == "drawParagraph"));

        // Animates between the styles without failing half way.
        tester.PumpWidget(new Center(child: new FlutterLogo(size: 100.0, style: FlutterLogoStyle.Horizontal)));
        tester.Pump(TimeSpan.FromMilliseconds(200));
        tester.PumpWidget(new Center(child: new FlutterLogo(size: 100.0, style: FlutterLogoStyle.Stacked)));
        tester.Pump(TimeSpan.FromMilliseconds(200));
        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }

    [Fact]
    public void DefaultGenerateInitialRoutesPushesEveryPrefixThatExists()
    {
        IReadOnlyList<string?> Names(string initialRoute, Func<string, bool> exists, out object? error)
        {
            using var tester = new FrameworkDartTester();
            var key = new LabeledGlobalKey<NavigatorState>("navigator");
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Navigator(key: key, onGenerateRoute: settings => exists(settings.Name!)
                    ? new PageRouteBuilder(settings: settings, pageBuilder: (_, _, _) => new SizedBox())
                    : null)));
            IReadOnlyList<Route> routes = Navigator.DefaultGenerateInitialRoutes(key.CurrentState!, initialRoute);
            error = tester.TakeException();
            var names = routes.Select(route => route.Settings.Name).ToList();
            foreach (Route route in routes)
            {
                route.Dispose();
            }

            return names;
        }

        Assert.Equal(["/", "/a", "/a/b"], Names("/a/b", _ => true, out _));
        Assert.Equal(["/", "/a/b"], Names("/a/b", name => name != "/a", out _));
        Assert.Equal(["a"], Names("a", _ => true, out _));
        Assert.Equal(["/"], Names("a", name => name == "/", out _));
        Assert.Equal(["/"], Names("/a/b", name => name != "/a/b", out object? error));
        if (Constants.KDebugMode)
        {
            Assert.Contains("The requested route name was: \"/a/b\"", error!.ToString());
        }
    }

    [Fact]
    public void ModalRouteWithNamePopsUntilTheNamedRoute()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>("navigator");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Navigator(key: key, onGenerateRoute: settings => new PageRouteBuilder(
                settings: settings,
                pageBuilder: (_, _, _) => new Text(settings.Name!)))));
        _ = key.CurrentState!.PushNamed("/one");
        _ = key.CurrentState!.PushNamed("/two");
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("/two"));
        key.CurrentState!.PopUntil(ModalRoute.WithName("/"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("/"));
        Finds.Nothing(Find.Text("/two"));
    }

    // cupertino_ui/test/debug_test.dart.
    [DebugOnlyFact]
    public void DebugCheckHasCupertinoLocalizationsThrows()
    {
        using var tester = new FrameworkDartTester();
        var unavailable = new UniqueKey();
        var available = new UniqueKey();
        tester.PumpWidget(new Container(
            key: unavailable,
            child: new Plumix.Cupertino.CupertinoApp(home: new Container(key: available))));
        FlutterError error = Assert.Throws<FlutterError>(() =>
            Plumix.Cupertino.CupertinoDebug.DebugCheckHasCupertinoLocalizations(
                tester.Element(Find.ByKey(unavailable))));
        Assert.Contains("No CupertinoLocalizations found", error.ToString());
        Assert.True(Plumix.Cupertino.CupertinoDebug.DebugCheckHasCupertinoLocalizations(
            tester.Element(Find.ByKey(available))));
    }

    [DebugOnlyFact]
    public void TransitionRouteCannotBeReusedAfterItIsDisposed()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>("navigator");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Navigator(key: key, onGenerateRoute: settings => new PageRouteBuilder(
                settings: settings,
                pageBuilder: (_, _, _) => new SizedBox()))));
        var route = new PageRouteBuilder(pageBuilder: (_, _, _) => new SizedBox());
        _ = key.CurrentState!.Push(route);
        tester.PumpAndSettle();
        key.CurrentState!.Pop();
        tester.PumpAndSettle();
        AssertionError error = Assert.ThrowsAny<AssertionError>(() => { _ = key.CurrentState!.Push(route); });
        Assert.Contains("after disposing it", error.ToString());
    }

    [Fact]
    public void WidgetStateMappersResolveTheFirstMatch()
    {
        var pressed = new HashSet<WidgetState> { WidgetState.Pressed };
        var none = new HashSet<WidgetState>();
        var side = new BorderSide(new Color(0xFF123456), 2.0);
        WidgetStateBorderSide sides = WidgetStateBorderSide.FromMap([new(WidgetState.Pressed, side)]);
        Assert.Equal(side, sides.Resolve(pressed));
        Assert.Null(sides.Resolve(none));

        var circle = new CircleBorder();
        WidgetStateOutlinedBorder shape = WidgetStateOutlinedBorder.FromMap([new(WidgetState.Pressed, circle)]);
        Assert.Same(circle, shape.Resolve(pressed));
        Assert.Null(shape.Resolve(none));
        Assert.Same(circle, WidgetStateOutlinedBorder.ResolveWith(_ => circle).Resolve(none));
        // Outside a component that resolves it, it is a plain rounded rectangle.
        Assert.IsType<RoundedRectangleBorder>(shape.CopyWith(side));

        WidgetStateMouseCursor cursor = WidgetStateMouseCursor.FromMap(
        [
            new(WidgetState.Pressed, SystemMouseCursors.Grab),
            new(WidgetStatesConstraint.Any, SystemMouseCursors.Basic),
        ]);
        Assert.Equal(SystemMouseCursors.Grab, cursor.Resolve(pressed));
        Assert.Equal(SystemMouseCursors.Basic, cursor.Resolve(none));
        Assert.Throws<ArgumentException>(
            () => WidgetStateMouseCursor.FromMap([new(WidgetState.Pressed, SystemMouseCursors.Grab)]).Resolve(none));
    }
}
