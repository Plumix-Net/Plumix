using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/tooltip.dart, tooltip_theme.dart, tooltip_visibility.dart
// Mirrors material-ui-src/test/tooltip_test.dart, tooltip_theme_test.dart, tooltip_visibility_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class TooltipDartParityTests : IDisposable
{
    private const string TooltipText = "TIP";

    private readonly FrameworkDartTester _tester;
    private readonly GlobalKey<TooltipState> _tooltipKey = new LabeledGlobalKey<TooltipState>(null);

    public TooltipDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester(fakeGestureTimers: true, semanticsEnabled: true);
    }

    public void Dispose()
    {
        Tooltip.DismissAllToolTips();
        _tester.PumpWidget(new SizedBox());
        _tester.PumpAndSettle();
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static ThemeData Ahem(
        bool useMaterial3 = true,
        Brightness? brightness = null,
        TooltipThemeData? tooltipTheme = null) =>
        new(
            fontFamily: TestFonts.Ahem,
            useMaterial3: useMaterial3,
            brightness: brightness,
            tooltipTheme: tooltipTheme);

    // Dart's `_findTooltipContainer`.
    private static Finder TooltipContainer(string text = TooltipText) =>
        Find.Ancestor(of: Find.Text(text), matching: Find.ByType<Container>());

    private void Show()
    {
        _tooltipKey.CurrentState!.EnsureTooltipVisible();
        // Faded in, show timer started (and at 0.0).
        _tester.Pump(TimeSpan.FromSeconds(2));
    }

    private void PumpApp(Widget home, ThemeData? theme = null) =>
        _tester.PumpWidget(new MaterialApp(theme: theme ?? Ahem(), home: home));

    private static Widget Target() => new Container(width: 100.0, height: 100.0, color: MaterialColors.Green);

    private void PumpPositioned(
        double left,
        double top,
        double height,
        double verticalOffset,
        bool preferBelow,
        double padding = 0.0,
        bool useMaterial3 = true,
        double outerPadding = 0.0,
        TooltipThemeData? tooltipTheme = null)
    {
        PumpApp(
            new Padding(
                EdgeInsets.All(outerPadding),
                new Overlay(initialEntries:
                [
                    new OverlayEntry(_ => new Stack(children:
                    [
                        new Positioned(
                            left: left,
                            top: top,
                            child: tooltipTheme is null
                                ? new Tooltip(
                                    key: _tooltipKey,
                                    message: TooltipText,
                                    height: height,
                                    padding: EdgeInsets.All(padding),
                                    verticalOffset: verticalOffset,
                                    preferBelow: preferBelow,
                                    child: SizedBox.Shrink())
                                : new Tooltip(key: _tooltipKey, message: TooltipText, child: SizedBox.Shrink())),
                    ])),
                ])),
            Ahem(useMaterial3, tooltipTheme: tooltipTheme));
        Show();
    }

    // Flutter: 'Does tooltip end up in the right place - center', '- center with padding outside overlay'
    [Theory]
    [InlineData(0.0, 300.0, 20.0)]
    [InlineData(20.0, 320.0, 40.0)]
    public void PlacedAtTheCenter(double outerPadding, double x, double y)
    {
        PumpPositioned(
            300.0,
            0.0,
            20.0,
            20.0,
            preferBelow: false,
            padding: 5.0,
            outerPadding: outerPadding);
        Rect tip = _tester.GetRect(TooltipContainer());
        Assert.Equal(x, tip.TopCenter.Dx, 6);
        Assert.Equal(y, tip.Top, 6);
    }

    // Flutter: 'Material2/3 - Does tooltip end up in the right place - top left'
    [Theory]
    [InlineData(false, 24.0)]
    [InlineData(true, 30.0)]
    public void PlacedAtTheTopLeft(bool useMaterial3, double height)
    {
        PumpPositioned(
            0.0,
            0.0,
            20.0,
            20.0,
            preferBelow: false,
            padding: 5.0,
            useMaterial3: useMaterial3);
        Rect tip = _tester.GetRect(TooltipContainer());
        Assert.Equal(height, tip.Height);
        Assert.Equal(new Offset(10.0, 20.0), tip.TopLeft);
    }

    // Flutter: '- center prefer above fits', '- center prefer above does not fit',
    // '- center prefer below fits', also from ThemeData.tooltipTheme and TooltipTheme
    [Theory]
    [InlineData(300.0, 100.0, false, 100.0, false)]
    [InlineData(299.0, 190.0, false, 399.0, false)]
    [InlineData(300.0, 190.0, true, 400.0, false)]
    [InlineData(300.0, 100.0, false, 100.0, true)]
    [InlineData(299.0, 190.0, false, 399.0, true)]
    [InlineData(300.0, 190.0, true, 400.0, true)]
    public void PlacedAboveOrBelow(double targetTop, double height, bool preferBelow, double top, bool fromTheme)
    {
        PumpPositioned(
            400.0,
            targetTop,
            height,
            100.0,
            preferBelow,
            tooltipTheme: fromTheme
                ? new TooltipThemeData(
                    Height: height,
                    Padding: EdgeInsets.Zero,
                    VerticalOffset: 100.0,
                    PreferBelow: preferBelow)
                : null);
        Rect tip = _tester.GetRect(TooltipContainer());
        Assert.Equal(height, tip.Height);
        Assert.Equal(top, tip.Top);
        Assert.Equal(top + height, tip.Bottom);
    }

    // Flutter: 'Material2/3 - ... way off to the right', 'Material2/3 - ... near the edge'
    [Theory]
    [InlineData(1600.0, false, 14.0)]
    [InlineData(1600.0, true, 20.0)]
    [InlineData(780.0, false, 14.0)]
    [InlineData(780.0, true, 20.0)]
    public void KeptInsideTheRightEdge(double left, bool useMaterial3, double height)
    {
        PumpPositioned(left, 300.0, 10.0, 10.0, preferBelow: true, useMaterial3: useMaterial3);
        Rect tip = _tester.GetRect(TooltipContainer());
        Assert.Equal(height, tip.Height);
        Assert.Equal(310.0, tip.Top);
        Assert.Equal(790.0, tip.Right, 6);
        Assert.Equal(310.0 + height, tip.Bottom);
    }

    // Flutter: 'Tooltip should be fully visible when MediaQuery.viewInsets > 0'
    [Fact]
    public void FullyVisibleWithViewInsets()
    {
        void Build(double viewInset)
        {
            _tester.PumpWidget(new MediaQuery(
                data: new MediaQueryData(
                    Size: new Size(800.0, 600.0),
                    ViewInsets: EdgeInsets.Only(bottom: viewInset)),
                child: new MaterialApp(
                    useInheritedMediaQuery: true,
                    theme: Ahem(),
                    home: new Scaffold(floatingActionButton: new FloatingActionButton(
                        tooltip: TooltipText,
                        onPressed: () => { },
                        child: new Icon(Icons.Add))))));
            _tester.Pump(TimeSpan.FromDays(1));
            _tester.PumpAndSettle();
        }

        Finder fab = Find.ByType<FloatingActionButton>();
        foreach (double viewInset in new[] { 0.0, 300.0 })
        {
            Build(viewInset);
            _tester.LongPress(fab);
            _tester.Pump(TimeSpan.FromMilliseconds(500));
            Assert.True(_tester.GetTopRight(TooltipContainer()).Dy < _tester.GetTopRight(fab).Dy);
        }
    }

    // Flutter: 'Custom tooltip margin', 'Tooltip margin - ThemeData', 'Tooltip margin - TooltipTheme'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CustomMargin(bool fromTheme)
    {
        const double margin = 10.0;
        Widget tooltip = fromTheme
            ? new TooltipTheme(
                new TooltipThemeData(Padding: EdgeInsets.Zero, Margin: EdgeInsets.All(margin)),
                new Tooltip(key: _tooltipKey, message: TooltipText, child: SizedBox.Shrink()))
            : new Tooltip(
                key: _tooltipKey,
                message: TooltipText,
                padding: EdgeInsets.Zero,
                margin: EdgeInsets.All(margin),
                child: SizedBox.Shrink());
        PumpApp(tooltip);
        Show();
        Rect tip = _tester.GetRect(TooltipContainer());
        Rect content = _tester.GetRect(Find.Text(TooltipText));
        // The min height of the box is larger than the text, which the Center then centers.
        Assert.Equal(tip.Left + margin, content.Left, 6);
        Assert.Equal(tip.Top + margin, content.Top, 6);
        Assert.Equal(tip.Right - margin, content.Right, 6);
        Assert.Equal(tip.Bottom - margin, content.Bottom, 6);
    }

    // Flutter: 'Material2/3 - Default tooltip message textStyle - light/dark',
    // 'Tooltip overlay wrapped with a non-fallback DefaultTextStyle widget',
    // 'Tooltip should pass its default text style down to widget spans'
    [Theory]
    [InlineData(false, Brightness.Light)]
    [InlineData(true, Brightness.Light)]
    [InlineData(false, Brightness.Dark)]
    [InlineData(true, Brightness.Dark)]
    public void DefaultMessageTextStyle(bool useMaterial3, Brightness brightness)
    {
        var theme = new ThemeData(useMaterial3: useMaterial3, brightness: brightness);
        PumpApp(new Tooltip(key: _tooltipKey, message: TooltipText, child: Target()), theme);
        Show();
        TextStyle style = _tester.Widget<Text>(Find.Text(TooltipText)).Style!;
        ColorMatchers.AssertSameColorAs(
            brightness == Brightness.Light ? MaterialColors.White : MaterialColors.Black,
            style.Color);
        Assert.Equal("Roboto", style.FontFamily);
        Assert.Equal(TextDecoration.None, style.Decoration);
        Assert.Equal(14.0, style.FontSize);
        DefaultTextStyle inherited = _tester.Widget<DefaultTextStyle>(
            Find.Ancestor(of: Find.Text(TooltipText), matching: Find.ByType<DefaultTextStyle>()).First);
        Assert.Equal(style, inherited.Style);
    }

    // Flutter: 'Custom tooltip message textStyle', 'Tooltip should apply provided text style to rich messages',
    // 'Tooltip message textStyle - ThemeData.tooltipTheme', '- TooltipTheme'
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void CustomMessageTextStyle(bool rich, bool fromTheme)
    {
        var expected = new TextStyle(Color: MaterialColors.Orange, Decoration: TextDecoration.Underline);
        PumpApp(
            new Tooltip(
                key: _tooltipKey,
                message: rich ? null : TooltipText,
                richMessage: rich ? new TextSpan(text: TooltipText) : null,
                textStyle: fromTheme ? null : expected,
                child: Target()),
            Ahem(tooltipTheme: fromTheme ? new TooltipThemeData(TextStyle: expected) : null));
        Show();
        Assert.Same(expected, _tester.Widget<Text>(Find.Text(TooltipText)).Style);
        Assert.Same(expected, _tester.Widget<DefaultTextStyle>(
            Find.Ancestor(of: Find.Text(TooltipText), matching: Find.ByType<DefaultTextStyle>()).First).Style);
    }

    // Flutter: 'Custom tooltip message textAlign', 'Tooltip message textAlign - TooltipTheme'
    [Fact]
    public void CustomMessageTextAlign()
    {
        void Check(TextAlign? align, TextAlign? themeAlign, TextAlign expected)
        {
            PumpApp(new TooltipTheme(
                new TooltipThemeData(TextAlign: themeAlign),
                new Tooltip(key: _tooltipKey, textAlign: align, message: TooltipText, child: Target())));
            Show();
            Assert.Equal(expected, _tester.Widget<Text>(Find.Text(TooltipText)).TextAlign);
        }

        Check(null, null, TextAlign.Start);
        Check(TextAlign.Center, null, TextAlign.Center);
        Check(null, TextAlign.End, TextAlign.End);
        Check(TextAlign.Center, TextAlign.End, TextAlign.Center);
    }

    // Flutter: 'Material2/3 - Does tooltip end up with the right default size, shape, and color',
    // 'Material2/3 - Tooltip default size, shape, and color test for Desktop'
    [Theory]
    [InlineData(false, TargetPlatform.Android, 74.0, 32.0)]
    [InlineData(true, TargetPlatform.Android, 74.75, 32.0)]
    [InlineData(false, TargetPlatform.MacOS, 52.0, 24.0)]
    [InlineData(true, TargetPlatform.Linux, 52.75, 25.0)]
    public void DefaultSizeShapeAndColor(bool useMaterial3, TargetPlatform platform, double width, double height)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        PumpApp(
            new Tooltip(key: _tooltipKey, message: TooltipText, child: SizedBox.Shrink()),
            Ahem(useMaterial3));
        Show();
        RenderBox tip = _tester.RenderObject<RenderBox>(TooltipContainer());
        Assert.Equal(width, tip.Size.Width, 3);
        Assert.Equal(height, tip.Size.Height);
        PaintAssert.Paints(tip, PaintPattern.Paints.RRect(
            rrect: RRect.FromRectAndRadius(tip.PaintBounds, Radius.Circular(4.0)),
            color: new Color(0xe6616161)));
    }

    // Flutter: 'Material2/3 - Can tooltip decoration be customized', 'Tooltip decoration - ...'
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void DecorationCanBeCustomized(bool useMaterial3, bool fromTheme)
    {
        var decoration = new ShapeDecoration(Shape: new StadiumBorder(), Color: new Color(0x80800000));
        PumpApp(
            new Tooltip(
                key: _tooltipKey,
                decoration: fromTheme ? null : decoration,
                message: TooltipText,
                child: SizedBox.Shrink()),
            Ahem(useMaterial3, tooltipTheme: fromTheme ? new TooltipThemeData(Decoration: decoration) : null));
        Show();
        RenderBox tip = _tester.RenderObject<RenderBox>(TooltipContainer());
        Assert.Equal(32.0, tip.Size.Height);
        Assert.Equal(useMaterial3 ? 74.75 : 74.0, tip.Size.Width, 3);
        PaintAssert.Paints(tip, PaintPattern.Paints.RRect(color: new Color(0x80800000)));
    }

    // Flutter: 'Material2/3 - Tooltip text scales with textScaler'
    [Theory]
    [InlineData(false, 1.0, 42.0, 14.0, 32.0)]
    [InlineData(false, 4.0, 168.0, 56.0, 64.0)]
    [InlineData(true, 1.0, 42.75, 20.0, 32.0)]
    [InlineData(true, 4.0, 168.75, 80.0, 88.0)]
    public void TextScales(bool useMaterial3, double scale, double width, double height, double tipHeight)
    {
        PumpApp(
            new MediaQuery(
                data: new MediaQueryData(TextScaler: TextScaler.Linear(scale)),
                child: new Navigator(onGenerateRoute: _ => new MaterialPageRoute(_ => new Center(
                    child: new Tooltip(message: TooltipText, child: Target()))))),
            Ahem(useMaterial3));
        _tester.LongPress(Find.ByType<Tooltip>());
        Finds.OneWidget(Find.Text(TooltipText));
        Assert.Equal(width, _tester.GetSize(Find.Text(TooltipText)).Width, 2);
        Assert.Equal(height, _tester.GetSize(Find.Text(TooltipText)).Height, 2);
        Assert.Equal(tipHeight, _tester.GetSize(TooltipContainer()).Height, 2);
    }

    // Flutter: 'Tooltip should not be shown with empty message (with child / without child)'
    [Fact]
    public void NotShownWithAnEmptyMessage()
    {
        PumpApp(new Tooltip(key: _tooltipKey, message: string.Empty, child: new Icon(Icons.Refresh)));
        Finds.OneWidget(Find.ByIcon(Icons.Refresh));
        Finds.Nothing(Find.ByType<RawTooltip>());
        Assert.False(_tooltipKey.CurrentState!.EnsureTooltipVisible());

        PumpApp(new Center(child: new Tooltip(key: _tooltipKey, richMessage: new TextSpan(text: string.Empty))));
        Finds.Nothing(Find.ByType<RawTooltip>());
        Assert.Equal(Size.Zero, _tester.GetSize(Find.ByType<Tooltip>()));
    }

    // Flutter: 'Tooltip should not ignore users tap on richMessage'
    [Fact]
    public void RichMessageReceivesTaps()
    {
        bool isTapped = false;
        using var recognizer = new TapGestureRecognizer { OnTap = () => isTapped = true };
        PumpApp(new Tooltip(
            richMessage: new TextSpan(text: TooltipText, recognizer: recognizer),
            showDuration: TimeSpan.FromSeconds(5),
            triggerMode: TooltipTriggerMode.Tap,
            child: new Icon(Icons.Refresh)));
        Finds.Nothing(Find.Text(TooltipText));
        _tester.Tap(Find.ByType<Tooltip>());
        _tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.OneWidget(Find.Text(TooltipText));
        _tester.Tap(Find.Text(TooltipText));
        Assert.True(isTapped);
    }

    // Flutter: 'Tooltip does not rebuild for fade in / fade out animation'
    [Fact]
    public void DoesNotRebuildForTheFade()
    {
        PumpApp(new Center(child: SizedBox.Square(10.0, child: new Tooltip(
            message: TooltipText,
            waitDuration: TimeSpan.FromSeconds(1),
            triggerMode: TooltipTriggerMode.LongPress,
            child: SizedBox.Expand()))));
        TooltipState state = _tester.State<TooltipState>(Find.ByType<Tooltip>());
        Element element = _tester.Element(Find.ByType<Tooltip>());
        Assert.False(element.Dirty);
        Assert.True(state.EnsureTooltipVisible());
        Assert.False(element.Dirty);
        _tester.Pump(TimeSpan.FromSeconds(1));
        Assert.False(element.Dirty);
        Assert.True(Tooltip.DismissAllToolTips());
        Assert.False(element.Dirty);
        _tester.Pump(TimeSpan.FromSeconds(1));
        Assert.False(element.Dirty);
    }

    // The box is built with the tooltip, so a visible tooltip follows a theme change.
    [Fact]
    public void VisibleTooltipFollowsAThemeChange()
    {
        void Build(Color color) => PumpApp(new TooltipTheme(
            new TooltipThemeData(Decoration: new BoxDecoration(Color: color)),
            new Tooltip(key: _tooltipKey, message: TooltipText, child: Target())));

        Build(MaterialColors.Red);
        _tooltipKey.CurrentState!.EnsureTooltipVisible();
        _tester.Pump(TimeSpan.FromMilliseconds(300));
        Build(MaterialColors.Blue);
        _tester.Pump();
        Container container = _tester.Widget<Container>(TooltipContainer());
        ColorMatchers.AssertSameColorAs(MaterialColors.Blue, ((BoxDecoration)container.Decoration!).Color);
    }

    // Flutter: 'Tooltip mouse cursor behavior'
    [DebugOnlyFact]
    public void MouseCursorBehavior()
    {
        PumpApp(new Center(child: new Tooltip(
            message: TooltipText,
            mouseCursor: SystemMouseCursors.Grab,
            child: SizedBox.Square(50.0))));
        TestGesture gesture = _tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(new Offset(10.0, 10.0));
        _tester.Pump();
        MouseCursor? Active() => RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);
        Assert.Equal(SystemMouseCursors.Basic, Active());
        gesture.MoveTo(_tester.GetCenter(Find.ByType<Tooltip>()));
        _tester.Pump();
        Assert.Equal(SystemMouseCursors.Grab, Active());
        gesture.RemovePointer();
        _tester.PumpAndSettle();
    }

    // Flutter: 'Tooltip overlay ignores pointer by default when passing simple message', 'Tooltip overlay
    // with richMessage ignores pointer when passing ignorePointer: true'
    [Theory]
    [InlineData(false, null, true)]
    [InlineData(false, false, false)]
    [InlineData(true, null, false)]
    [InlineData(true, true, true)]
    public void OverlayPointerHandling(bool rich, bool? ignorePointer, bool expected)
    {
        PumpApp(new Tooltip(
            key: _tooltipKey,
            message: rich ? null : TooltipText,
            richMessage: rich ? new TextSpan(text: TooltipText) : null,
            ignorePointer: ignorePointer,
            child: Target()));
        Show();
        Assert.Equal(
            expected,
            _tester.WidgetList<IgnorePointer>(Find.Ancestor(
                of: TooltipContainer(),
                matching: Find.ByType<IgnorePointer>())).First().Ignoring);
    }

    // Flutter: 'Tooltip respects and prefers the given constraints over theme constraints',
    // 'Tooltip respects constraints from the ambient theme'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PrefersTheGivenConstraints(bool given)
    {
        PumpApp(
            new Tooltip(
                key: _tooltipKey,
                message: TooltipText,
                constraints: given ? BoxConstraints.TightFor(width: 500, height: 250) : null,
                padding: EdgeInsets.Zero,
                child: Target()),
            Ahem(tooltipTheme: new TooltipThemeData(
                Constraints: BoxConstraints.TightFor(width: 300, height: 150))));
        Show();
        Assert.Equal(given ? new Size(500, 250) : new Size(300, 150), _tester.GetSize(TooltipContainer()));
    }

    // Flutter: 'Tooltip does not show while transitioning from another page'
    [Fact]
    public void DoesNotThrowWhileTransitioningFromAnotherPage()
    {
        PumpApp(new Scaffold(
            appBar: new AppBar(leading: new Center(
                child: new Tooltip(message: "Hello", child: new Text("World")))),
            body: new Builder(context => new TextButton(
                onPressed: () => _ = Navigator.Of(context).Push(new CupertinoPageRoute<object?>(
                    _ => new Scaffold(appBar: new AppBar(title: new Text("Second Page"))))),
                child: new Text("Go to Second Page")))));
        _tester.Tap(Find.Text("Go to Second Page"));
        _tester.PumpAndSettle();
        TestGesture gesture = _tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        _tester.Tap(Find.ByType<BackButton>());
        _tester.Pump(TimeSpan.FromMilliseconds(250));
        gesture.MoveTo(_tester.GetCenter(Find.Text("World")));
        _tester.PumpAndSettle();
        Assert.Null(_tester.TakeException());
        gesture.RemovePointer();
        _tester.PumpAndSettle();
    }

    // Flutter: 'Custom tooltip positioning - positionDelegate parameter'
    [Fact]
    public void PositionDelegate()
    {
        PumpApp(new Scaffold(body: new Center(child: new Tooltip(
            message: TooltipText,
            positionDelegate: context => new Offset(
                context.Target.Dx + (context.TargetSize.Width / 2),
                context.Target.Dy - (context.TargetSize.Height / 2) - context.TooltipSize.Height),
            child: new SizedBox(width: 50, height: 50)))));
        _tester.LongPress(Find.ByType<Tooltip>());
        _tester.Pump(TimeSpan.FromSeconds(1));
        Offset target = _tester.GetCenter(Find.ByType<Tooltip>());
        Offset position = _tester.GetTopLeft(TooltipContainer());
        Assert.InRange(position.Dx, target.Dx + 20, target.Dx + 30);
        Assert.InRange(position.Dy, target.Dy - 25 - 37, target.Dy - 25 - 27);
    }

    // Flutter: 'Tooltip does not crash at zero area'
    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        _tester.View.PhysicalSize = Size.Zero;
        PumpApp(new Center(child: new Tooltip(key: _tooltipKey, message: "X")));
        Assert.Equal(Size.Zero, _tester.GetSize(Find.ByType<Tooltip>()));
        _tooltipKey.CurrentState!.EnsureTooltipVisible();
        _tester.Pump(TimeSpan.FromMilliseconds(300));
        Assert.Equal(Size.Zero, _tester.GetSize(Find.ByType<Tooltip>()));
        Finds.OneWidget(Find.Text("X"));
    }

    // Flutter: 'Tooltip should disappear even if mouse is hovering over the tooltip overlay',
    // tooltip_visibility_test.dart 'Tooltip shows when hovered when in TooltipVisibility with visible = true'
    // and '... with visible = false', 'Tooltip does not build MouseRegion ...'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void HoverFollowsTheVisibility(bool visible)
    {
        PumpApp(new Center(child: new TooltipVisibility(
            visible: visible,
            child: new Tooltip(key: _tooltipKey, message: TooltipText, child: new Text("Hover me")))));
        Assert.Equal(visible, _tester.Any(Find.ByType<RawTooltip>()));
        TestGesture gesture = _tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(Offset.Zero);
        gesture.MoveTo(_tester.GetCenter(Find.Text("Hover me")));
        _tester.Pump();
        _tester.Pump(TimeSpan.FromMilliseconds(300));
        Assert.Equal(visible, _tester.Any(Find.Text(TooltipText)));
        if (visible)
        {
            gesture.MoveTo(_tester.GetCenter(Find.Text(TooltipText)));
            _tester.Pump();
            _tester.PumpAndSettle(TimeSpan.FromSeconds(1));
            Finds.Nothing(Find.Text(TooltipText));
        }

        gesture.RemovePointer();
        _tester.PumpAndSettle();
    }

    // Flutter: 'Tooltip triggers manually when in TooltipVisibility with visible = true / false'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ManualTriggerFollowsTheVisibility(bool visible)
    {
        PumpApp(new TooltipVisibility(
            visible: visible,
            child: new Tooltip(key: _tooltipKey, message: TooltipText, child: Target())));
        Assert.Equal(visible, _tooltipKey.CurrentState!.EnsureTooltipVisible());
        _tester.Pump();
        Assert.Equal(visible, _tester.Any(Find.Text(TooltipText)));
    }

    // Flutter: 'Tooltip waitDuration / showDuration / exitDuration / triggerMode - ThemeData.tooltipTheme'
    [Fact]
    public void DurationsAndTriggerModeComeFromTheTheme()
    {
        PumpApp(
            new Center(child: new Tooltip(message: TooltipText, child: Target())),
            Ahem(tooltipTheme: new TooltipThemeData(
                TriggerMode: TooltipTriggerMode.Tap,
                ShowDuration: TimeSpan.FromSeconds(3),
                WaitDuration: TimeSpan.FromMilliseconds(500),
                ExitDuration: TimeSpan.FromSeconds(1))));
        _tester.Tap(Find.ByType<Tooltip>());
        _tester.Pump();
        Finds.OneWidget(Find.Text(TooltipText));
        _tester.Pump(TimeSpan.FromMilliseconds(2900));
        Finds.OneWidget(Find.Text(TooltipText));
        _tester.Pump(TimeSpan.FromMilliseconds(200));
        _tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));

        TestGesture gesture = _tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(Offset.Zero);
        gesture.MoveTo(_tester.GetCenter(Find.ByType<Tooltip>()));
        _tester.Pump();
        _tester.Pump(TimeSpan.FromMilliseconds(250));
        Finds.Nothing(Find.Text(TooltipText));
        _tester.Pump(TimeSpan.FromMilliseconds(250));
        _tester.Pump();
        Finds.OneWidget(Find.Text(TooltipText));
        gesture.MoveTo(Offset.Zero);
        _tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.OneWidget(Find.Text(TooltipText));
        _tester.Pump(TimeSpan.FromMilliseconds(600));
        _tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
        gesture.RemovePointer();
    }

    // Flutter: 'Semantics included by default', 'Semantics excluded'
    [Theory]
    [InlineData(null, null, true)]
    [InlineData(null, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    public void SemanticsInclusion(bool? exclude, bool? themeExcludes, bool included)
    {
        PumpApp(
            new Center(child: new Tooltip(
                message: "Foo",
                excludeFromSemantics: exclude,
                child: new Text("Bar"))),
            Ahem(tooltipTheme: new TooltipThemeData(ExcludeFromSemantics: themeExcludes)));
        SemanticsNode node = _tester.GetSemantics(Find.Text("Bar"));
        Assert.Equal("Bar", node.Label);
        Assert.Equal(included ? "Foo" : string.Empty, node.Tooltip ?? string.Empty);
    }
}
