using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/tooltip_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class TooltipUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Does tooltip end up in the right place - center")]
    public void DoesTooltipEndUpInTheRightPlaceCenter()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new Stack(children: [
                    new Positioned(
                        left: 300.0,
                        top: 0.0,
                        child: new Tooltip(
                            key: tooltipKey,
                            message: TooltipText,
                            height: 20.0,
                            padding: EdgeInsets.All(5.0),
                            verticalOffset: 20.0,
                            preferBelow: false,
                            child: SizedBox.Shrink()))
                ]);
            })
        ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Offset tipInGlobal = tip.LocalToGlobal(tip.Size.TopCenter(Offset.Zero));
        // The exact position of the left side depends on the font the test framework
        // happens to pick, so we don't test that.
        Assert.Equal(300.0, tipInGlobal.Dx);
        Assert.Equal(20.0, tipInGlobal.Dy);
    }

    [Fact(DisplayName = "Does tooltip end up in the right place - center with padding outside overlay")]
    public void DoesTooltipEndUpInTheRightPlaceCenterWithPaddingOutsideOverlay()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Padding(
            EdgeInsets.All(20),
            child: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Stack(children: [
                        new Positioned(
                            left: 300.0,
                            top: 0.0,
                            child: new Tooltip(
                                key: tooltipKey,
                                message: TooltipText,
                                height: 20.0,
                                padding: EdgeInsets.All(5.0),
                                verticalOffset: 20.0,
                                preferBelow: false,
                                child: SizedBox.Shrink()))
                    ]);
                })
            ]))));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Offset tipInGlobal = tip.LocalToGlobal(tip.Size.TopCenter(Offset.Zero));
        // The exact position of the left side depends on the font the test framework
        // happens to pick, so we don't test that.
        Assert.Equal(320.0, tipInGlobal.Dx);
        Assert.Equal(40.0, tipInGlobal.Dy);
    }

    [Fact(DisplayName = "Material2 - Does tooltip end up in the right place - top left")]
    public void Material2DoesTooltipEndUpInTheRightPlaceTopLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Stack(children: [
                        new Positioned(
                            left: 0.0,
                            top: 0.0,
                            child: new Tooltip(
                                key: tooltipKey,
                                message: TooltipText,
                                height: 20.0,
                                padding: EdgeInsets.All(5.0),
                                verticalOffset: 20.0,
                                preferBelow: false,
                                child: SizedBox.Shrink()))
                    ]);
                })
            ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(24.0, tip.Size.Height); // 14.0 height + 5.0 padding * 2 (top, bottom)
        Assert.Equal(new Offset(10.0, 20.0), tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)));
    }

    [Fact(DisplayName = "Material3 - Does tooltip end up in the right place - top left")]
    public void Material3DoesTooltipEndUpInTheRightPlaceTopLeft()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new Stack(children: [
                    new Positioned(
                        left: 0.0,
                        top: 0.0,
                        child: new Tooltip(
                            key: tooltipKey,
                            message: TooltipText,
                            height: 20.0,
                            padding: EdgeInsets.All(5.0),
                            verticalOffset: 20.0,
                            preferBelow: false,
                            child: SizedBox.Shrink()))
                ]);
            })
        ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(30.0, tip.Size.Height); // 20.0 height + 5.0 padding * 2 (top, bottom)
        Assert.Equal(new Offset(10.0, 20.0), tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)));
    }

    [Fact(DisplayName = "Does tooltip end up in the right place - center prefer above fits")]
    public void DoesTooltipEndUpInTheRightPlaceCenterPreferAboveFits()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new Stack(children: [
                    new Positioned(
                        left: 400.0,
                        top: 300.0,
                        child: new Tooltip(
                            key: tooltipKey,
                            message: TooltipText,
                            height: 100.0,
                            padding: EdgeInsets.Zero,
                            verticalOffset: 100.0,
                            preferBelow: false,
                            child: SizedBox.Shrink()))
                ]);
            })
        ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(100.0, tip.Size.Height);
        Assert.Equal(100.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(200.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Does tooltip end up in the right place - center prefer above does not fit")]
    public void DoesTooltipEndUpInTheRightPlaceCenterPreferAboveDoesNotFit()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new Stack(children: [
                    new Positioned(
                        left: 400.0,
                        top: 299.0,
                        child: new Tooltip(
                            key: tooltipKey,
                            message: TooltipText,
                            height: 190.0,
                            padding: EdgeInsets.Zero,
                            verticalOffset: 100.0,
                            preferBelow: false,
                            child: SizedBox.Shrink()))
                ]);
            })
        ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        // we try to put it here but it doesn't fit:
        // so we put it here:
        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(190.0, tip.Size.Height);
        Assert.Equal(399.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(589.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Does tooltip end up in the right place - center prefer below fits")]
    public void DoesTooltipEndUpInTheRightPlaceCenterPreferBelowFits()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new Stack(children: [
                    new Positioned(
                        left: 400.0,
                        top: 300.0,
                        child: new Tooltip(
                            key: tooltipKey,
                            message: TooltipText,
                            height: 190.0,
                            padding: EdgeInsets.Zero,
                            verticalOffset: 100.0,
                            preferBelow: true,
                            child: SizedBox.Shrink()))
                ]);
            })
        ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(190.0, tip.Size.Height);
        Assert.Equal(400.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(590.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Material2 - Does tooltip end up in the right place - way off to the right")]
    public void Material2DoesTooltipEndUpInTheRightPlaceWayOffToTheRight()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Stack(children: [
                        new Positioned(
                            left: 1600.0,
                            top: 300.0,
                            child: new Tooltip(
                                key: tooltipKey,
                                message: TooltipText,
                                height: 10.0,
                                padding: EdgeInsets.Zero,
                                verticalOffset: 10.0,
                                preferBelow: true,
                                child: SizedBox.Shrink()))
                    ]);
                })
            ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(14.0, tip.Size.Height);
        Assert.Equal(310.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(790.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dx);
        Assert.Equal(324.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Material3 - Does tooltip end up in the right place - way off to the right")]
    public void Material3DoesTooltipEndUpInTheRightPlaceWayOffToTheRight()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new Stack(children: [
                    new Positioned(
                        left: 1600.0,
                        top: 300.0,
                        child: new Tooltip(
                            key: tooltipKey,
                            message: TooltipText,
                            height: 10.0,
                            padding: EdgeInsets.Zero,
                            verticalOffset: 10.0,
                            preferBelow: true,
                            child: SizedBox.Shrink()))
                ]);
            })
        ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(20.0, tip.Size.Height);
        Assert.Equal(310.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(790.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dx);
        Assert.Equal(330.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Material2 - Does tooltip end up in the right place - near the edge")]
    public void Material2DoesTooltipEndUpInTheRightPlaceNearTheEdge()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Stack(children: [
                        new Positioned(
                            left: 780.0,
                            top: 300.0,
                            child: new Tooltip(
                                key: tooltipKey,
                                message: TooltipText,
                                height: 10.0,
                                padding: EdgeInsets.Zero,
                                verticalOffset: 10.0,
                                preferBelow: true,
                                child: SizedBox.Shrink()))
                    ]);
                })
            ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(14.0, tip.Size.Height);
        Assert.Equal(310.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(790.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dx);
        Assert.Equal(324.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Material3 - Does tooltip end up in the right place - near the edge")]
    public void Material3DoesTooltipEndUpInTheRightPlaceNearTheEdge()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new Stack(children: [
                    new Positioned(
                        left: 780.0,
                        top: 300.0,
                        child: new Tooltip(
                            key: tooltipKey,
                            message: TooltipText,
                            height: 10.0,
                            padding: EdgeInsets.Zero,
                            verticalOffset: 10.0,
                            preferBelow: true,
                            child: SizedBox.Shrink()))
                ]);
            })
        ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(20.0, tip.Size.Height);
        Assert.Equal(310.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(790.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dx);
        Assert.Equal(330.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Tooltip overlay wrapped with a non-fallback DefaultTextStyle widget")]
    public void TooltipOverlayWrappedWithANonFallbackDefaultTextStyleWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        // A Material widget is needed as an ancestor of the Text widget.
        // It is invalid to have text in a Material application that
        // does not have a Material ancestor.
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        tester.PumpWidget(new MaterialApp(home: new Tooltip(
            key: tooltipKey,
            message: TooltipText,
            child: new Container(width: 100.0, height: 100.0, color: MaterialColors.Green[500]))));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        TextStyle textStyle = tester.Widget<DefaultTextStyle>(Find.Ancestor(
            of: Find.Text(TooltipText),
            matching: Find.ByType<DefaultTextStyle>()).First).Style;

        // The default fallback text style results in a text with a
        // double underline of Color(0xffffff00).
        Assert.NotEqual(TextDecoration.Underline, textStyle.Decoration);
        Assert.NotEqual(new Color(0xffffff00), textStyle.DecorationColor);
        Assert.NotEqual(TextDecorationStyle.Double, textStyle.DecorationStyle);
    }

    [Fact(DisplayName = "Material2 - Does tooltip end up with the right default size, shape, and color")]
    public void Material2DoesTooltipEndUpWithTheRightDefaultSizeShapeAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Tooltip(key: tooltipKey, message: TooltipText, child: SizedBox.Shrink());
                })
            ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(32.0, tip.Size.Height);
        Assert.Equal(74.0, tip.Size.Width);
        PaintAssert.Paints(
            tip,
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(tip.PaintBounds, Radius.Circular(4.0)),
                    color: new Color(0xe6616161)));

        Container tooltipContainer = tester.FirstWidget<Container>(FindTooltipContainer(TooltipText));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 16.0, vertical: 4.0), tooltipContainer.Padding);
    }

    [Fact(DisplayName = "Material3 - Does tooltip end up with the right default size, shape, and color")]
    public void Material3DoesTooltipEndUpWithTheRightDefaultSizeShapeAndColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new Tooltip(key: tooltipKey, message: TooltipText, child: SizedBox.Shrink());
            })
        ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(32.0, tip.Size.Height);
        Assert.Equal(74.75, tip.Size.Width);
        PaintAssert.Paints(
            tip,
            PaintPattern.Paints
                .RRect(
                    rrect: RRect.FromRectAndRadius(tip.PaintBounds, Radius.Circular(4.0)),
                    color: new Color(0xe6616161)));

        Container tooltipContainer = tester.FirstWidget<Container>(FindTooltipContainer(TooltipText));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 16.0, vertical: 4.0), tooltipContainer.Padding);
    }

    [Fact(DisplayName = "Material2 - Can tooltip decoration be customized")]
    public void Material2CanTooltipDecorationBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        Decoration customDecoration = new ShapeDecoration(Shape: new StadiumBorder(), Color: new Color(0x80800000));
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Tooltip(
                        key: tooltipKey,
                        decoration: customDecoration,
                        message: TooltipText,
                        child: SizedBox.Shrink());
                })
            ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(32.0, tip.Size.Height);
        Assert.Equal(74.0, tip.Size.Width);
        PaintAssert.Paints(tip, PaintPattern.Paints.RRect(color: new Color(0x80800000)));
    }

    [Fact(DisplayName = "Material3 - Can tooltip decoration be customized")]
    public void Material3CanTooltipDecorationBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        Decoration customDecoration = new ShapeDecoration(Shape: new StadiumBorder(), Color: new Color(0x80800000));
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new Tooltip(
                    key: tooltipKey,
                    decoration: customDecoration,
                    message: TooltipText,
                    child: SizedBox.Shrink());
            })
        ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(32.0, tip.Size.Height);
        Assert.Equal(74.75, tip.Size.Width);
        PaintAssert.Paints(tip, PaintPattern.Paints.RRect(color: new Color(0x80800000)));
    }

    [Fact(DisplayName = "Material2 - Tooltip text scales with textScaler")]
    public void Material2TooltipTextScalesWithTextScaler()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp(string text, TextScaler textScaler)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MediaQuery(
                    data: new MediaQueryData(TextScaler: textScaler),
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Navigator(onGenerateRoute: _ =>
                        {
                            return new MaterialPageRoute<object?>(builder: _ =>
                            {
                                return new Center(child: new Tooltip(
                                    message: text,
                                    child: new Container(
                                        width: 100.0,
                                        height: 100.0,
                                        color: MaterialColors.Green[500])));
                            });
                        }))));
        }

        tester.PumpWidget(BuildApp(TooltipText, textScaler: TextScaler.NoScaling));
        tester.LongPress(Find.ByType<Tooltip>());
        Finds.OneWidget(Find.Text(TooltipText));
        Assert.Equal(new Size(42.0, 14.0), tester.GetSize(Find.Text(TooltipText)));
        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(32.0, tip.Size.Height);

        tester.PumpWidget(BuildApp(TooltipText, textScaler: TextScaler.Linear(4.0)));
        tester.LongPress(Find.ByType<Tooltip>());
        Finds.OneWidget(Find.Text(TooltipText));
        Assert.Equal(new Size(168.0, 56.0), tester.GetSize(Find.Text(TooltipText)));
        tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(64.0, tip.Size.Height);
    }

    [Fact(DisplayName = "Material3 - Tooltip text scales with textScaleFactor")]
    public void Material3TooltipTextScalesWithTextScaleFactor()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp(string text, TextScaler textScaler)
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(TextScaler: textScaler),
                child: new Navigator(onGenerateRoute: _ =>
                {
                    return new MaterialPageRoute<object?>(builder: _ =>
                    {
                        return new Center(child: new Tooltip(
                            message: text,
                            child: new Container(width: 100.0, height: 100.0, color: MaterialColors.Green[500])));
                    });
                })));
        }

        tester.PumpWidget(BuildApp(TooltipText, textScaler: TextScaler.NoScaling));
        tester.LongPress(Find.ByType<Tooltip>());
        Finds.OneWidget(Find.Text(TooltipText));
        Assert.Equal(42.75, tester.GetSize(Find.Text(TooltipText)).Width);
        Assert.Equal(20.0, tester.GetSize(Find.Text(TooltipText)).Height);
        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(32.0, tip.Size.Height);

        tester.PumpWidget(BuildApp(TooltipText, textScaler: TextScaler.Linear(4.0)));
        tester.LongPress(Find.ByType<Tooltip>());
        Finds.OneWidget(Find.Text(TooltipText));
        Assert.Equal(168.75, tester.GetSize(Find.Text(TooltipText)).Width);
        Assert.Equal(80.0, tester.GetSize(Find.Text(TooltipText)).Height);
        tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(88.0, tip.Size.Height);
    }

    [Fact(DisplayName = "Tooltip text displays with richMessage")]
    public void TooltipTextDisplaysWithRichMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        string textSpan1Text = "I am a rich tooltip message. ";
        string textSpan2Text = "I am another span of a rich tooltip message";
        tester.PumpWidget(new MaterialApp(home: new Tooltip(
            key: tooltipKey,
            richMessage: new TextSpan(text: textSpan1Text, children: [new TextSpan(text: textSpan2Text)]),
            child: new Container(width: 100.0, height: 100.0, color: MaterialColors.Green[500]))));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        RichText richText = tester.Widget<RichText>(Find.ByType<RichText>());
        Assert.Equal($"{textSpan1Text}{textSpan2Text}", richText.Text.ToPlainText());
    }

    [DebugOnlyFact(DisplayName = "Tooltip throws assertion error when both message and richMessage are specified")]
    public void TooltipThrowsAssertionErrorWhenBothMessageAndRichMessageAreSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.ThrowsAny<Exception>(() =>
        {
            new MaterialApp(home: new Tooltip(
                message: "I am a tooltip message.",
                richMessage: new TextSpan(
                    text: "I am a rich tooltip.",
                    children: [new TextSpan(text: "I am another span of a rich tooltip.")]),
                child: new Container(width: 100.0, height: 100.0, color: MaterialColors.Green[500])));
        });
    }

    [DebugOnlyFact(DisplayName = "default Tooltip debugFillProperties")]
    public void DefaultTooltipDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();

        new Tooltip(message: "message").DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(new List<string> { "\"message\"" }, description);
    }

    [DebugOnlyFact(DisplayName = "default Tooltip debugFillProperties with richMessage")]
    public void DefaultTooltipDebugFillPropertiesWithRichMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();

        new Tooltip(richMessage: new TextSpan(
            text: "This is a ",
            children: [new TextSpan(text: "richMessage")])).DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(new List<string> { "\"This is a richMessage\"" }, description);
    }

    [DebugOnlyFact(DisplayName = "Tooltip implements debugFillProperties")]
    public void TooltipImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();

        // Not checking controller, inputFormatters, focusNode
        new Tooltip(
            key: new ValueKey<string>("foo"),
            message: "message",
            decoration: new BoxDecoration(),
            waitDuration: TimeSpan.FromSeconds(1),
            showDuration: TimeSpan.FromSeconds(2),
            padding: EdgeInsets.Zero,
            margin: EdgeInsets.All(5.0),
            height: 100.0,
            excludeFromSemantics: true,
            preferBelow: false,
            verticalOffset: 50.0,
            triggerMode: TooltipTriggerMode.Manual,
            enableFeedback: true).DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            new List<string> {
                "\"message\"",
                "height: 100.0",
                "padding: EdgeInsets.zero",
                "margin: EdgeInsets.all(5.0)",
                "vertical offset: 50.0",
                "position: above",
                "semantics: excluded",
                "wait duration: 0:00:01.000000",
                "show duration: 0:00:02.000000",
                "triggerMode: TooltipTriggerMode.manual",
                "enableFeedback: true"
             },
            description);
    }

    [Fact(DisplayName = "Tooltip should not ignore users tap on richMessage")]
    public void TooltipShouldNotIgnoreUsersTapOnRichMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        bool isTapped = false;
        var recognizer = new TapGestureRecognizer();
        AddTearDown(() => recognizer.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Tooltip(
            richMessage: new TextSpan(
                text: TooltipText,
                recognizer: With(recognizer, it =>
                {
                    it.OnTap = () =>
                    {
                        isTapped = true;
                    };
                })),
            showDuration: TimeSpan.FromSeconds(5),
            triggerMode: TooltipTriggerMode.Tap,
            child: new Icon(Icons.Refresh))));

        Finder tooltip = Find.ByType<Tooltip>();
        Finds.Nothing(Find.Text(TooltipText));

        TestGestureTap(tester, tooltip);
        Finder textSpan = Find.Text(TooltipText);
        Finds.OneWidget(textSpan);

        TestGestureTap(tester, textSpan);
        Assert.True(isTapped);
    }

    [Fact(DisplayName = "Tooltip does not rebuild for fade in / fade out animation")]
    public void TooltipDoesNotRebuildForFadeInFadeOutAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Square(
            dimension: 10.0,
            child: new Tooltip(
                message: TooltipText,
                waitDuration: TimeSpan.FromSeconds(1),
                triggerMode: TooltipTriggerMode.LongPress,
                child: SizedBox.Expand())))));
        TooltipState tooltipState = tester.State<TooltipState>(Find.ByType<Tooltip>());
        var element = ((Element)tooltipState.Context);
        // The Tooltip widget itself is almost stateless thus doesn't need
        // rebuilding.
        Assert.False(element.Dirty);

        Assert.True(tooltipState.EnsureTooltipVisible());
        Assert.False(element.Dirty);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.False(element.Dirty);

        Assert.True(Tooltip.DismissAllToolTips());
        Assert.False(element.Dirty);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.False(element.Dirty);
    }

    [Fact(DisplayName = "Tooltip is not selectable")]
    public void TooltipIsNotSelectable()
    {
        using FrameworkDartTester tester = CreateTester();
        string tooltipText = "AAAAAAAAAAAAAAAAAAAAAAA";
        string? selectedText = null;
        tester.PumpWidget(new MaterialApp(home: new SelectionArea(
            onSelectionChanged: content =>
            {
                selectedText = content?.PlainText;
            },
            child: new Center(child: new Column(children: [
                new Text("Select Me"),
                new Tooltip(
                    message: tooltipText,
                    waitDuration: TimeSpan.FromSeconds(1),
                    triggerMode: TooltipTriggerMode.LongPress,
                    child: SizedBox.Square(dimension: 50))
            ])))));

        TooltipState tooltipState = tester.State<TooltipState>(Find.ByType<Tooltip>());

        Rect textRect = tester.GetRect(Find.Text("Select Me"));
        TestGesture gesture = tester.StartGesture(
            Alignment.CenterLeft.AlongSize(textRect.Size) + textRect.TopLeft,
            PointerDeviceKind.Touch);
        // Drag from centerLeft to centerRight to select the text.
        tester.Pump(TimeSpan.FromSeconds(1));
        gesture.MoveTo(Alignment.CenterRight.AlongSize(textRect.Size) + textRect.TopLeft);
        tester.Pump();

        tooltipState.EnsureTooltipVisible();
        tester.Pump();
        // Make sure the tooltip becomes visible.
        Finds.OneWidget(Find.Text(tooltipText));
        Assert.True(selectedText is not null);

        Rect tooltipTextRect = tester.GetRect(Find.Text(tooltipText));
        // Now drag from centerLeft to centerRight to select the tooltip text.
        gesture.MoveTo(Alignment.CenterLeft.AlongSize(tooltipTextRect.Size) + tooltipTextRect.TopLeft);
        tester.Pump();
        gesture.MoveTo(Alignment.CenterRight.AlongSize(tooltipTextRect.Size) + tooltipTextRect.TopLeft);
        tester.Pump();

        Assert.DoesNotContain("A", selectedText);
    }

    [Fact(DisplayName = "Tooltip overlay ignores pointer by default when passing simple message")]
    public void TooltipOverlayIgnoresPointerByDefaultWhenPassingSimpleMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        string tooltipMessage = "Tooltip message";

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new Tooltip(
            message: tooltipMessage,
            child: new ElevatedButton(onPressed: () => { }, child: new Text("Hover me")))))));

        Finder buttonFinder = Find.Text("Hover me");
        Finds.OneWidget(buttonFinder);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(buttonFinder));
        tester.PumpAndSettle();

        Finder tooltipFinder = Find.Text(tooltipMessage);
        Finds.OneWidget(tooltipFinder);

        Finder ignorePointerFinder = Find.ByType<IgnorePointer>();

        IgnorePointer ignorePointer = tester.Widget<IgnorePointer>(ignorePointerFinder.Last);
        Assert.True(ignorePointer.Ignoring);

        gesture.RemovePointer();
    }

    [Fact(DisplayName = "Tooltip overlay with simple message doesn't ignore pointer when passing ignorePointer: false")]
    public void TooltipOverlayWithSimpleMessageDoesnTIgnorePointerWhenPassingIgnorePointerFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        string tooltipMessage = "Tooltip message";

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new Tooltip(
            ignorePointer: false,
            message: tooltipMessage,
            child: new ElevatedButton(onPressed: () => { }, child: new Text("Hover me")))))));

        Finder buttonFinder = Find.Text("Hover me");
        Finds.OneWidget(buttonFinder);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(buttonFinder));
        tester.PumpAndSettle();

        Finder tooltipFinder = Find.Text(tooltipMessage);
        Finds.OneWidget(tooltipFinder);

        Finder ignorePointerFinder = Find.ByType<IgnorePointer>();

        IgnorePointer ignorePointer = tester.Widget<IgnorePointer>(ignorePointerFinder.Last);
        Assert.False(ignorePointer.Ignoring);

        gesture.RemovePointer();
    }

    [Fact(DisplayName = "Tooltip overlay doesn't ignore pointer by default when passing rich message")]
    public void TooltipOverlayDoesnTIgnorePointerByDefaultWhenPassingRichMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        InlineSpan richMessage = new TextSpan(children: [
            new TextSpan(text: "Rich ", style: new TextStyle(FontWeight: FontWeight.Bold)),
            new TextSpan(text: "Tooltip")
        ]);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new Tooltip(
            richMessage: richMessage,
            child: new ElevatedButton(onPressed: () => { }, child: new Text("Hover me")))))));

        Finder buttonFinder = Find.Text("Hover me");
        Finds.OneWidget(buttonFinder);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(buttonFinder));
        tester.PumpAndSettle();

        Finder tooltipFinder = Find.TextContaining("Rich Tooltip");
        Finds.OneWidget(tooltipFinder);

        Finder ignorePointerFinder = Find.ByType<IgnorePointer>();

        IgnorePointer ignorePointer = tester.Widget<IgnorePointer>(ignorePointerFinder.Last);
        Assert.False(ignorePointer.Ignoring);

        gesture.RemovePointer();
    }

    [Fact(DisplayName = "Tooltip overlay with richMessage ignores pointer when passing ignorePointer: true")]
    public void TooltipOverlayWithRichMessageIgnoresPointerWhenPassingIgnorePointerTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        InlineSpan richMessage = new TextSpan(children: [
            new TextSpan(text: "Rich ", style: new TextStyle(FontWeight: FontWeight.Bold)),
            new TextSpan(text: "Tooltip")
        ]);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new Tooltip(
            ignorePointer: true,
            richMessage: richMessage,
            child: new ElevatedButton(onPressed: () => { }, child: new Text("Hover me")))))));

        Finder buttonFinder = Find.Text("Hover me");
        Finds.OneWidget(buttonFinder);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(buttonFinder));
        tester.PumpAndSettle();

        Finder tooltipFinder = Find.TextContaining("Rich Tooltip");
        Finds.OneWidget(tooltipFinder);

        Finder ignorePointerFinder = Find.ByType<IgnorePointer>();

        IgnorePointer ignorePointer = tester.Widget<IgnorePointer>(ignorePointerFinder.Last);
        Assert.True(ignorePointer.Ignoring);

        gesture.RemovePointer();
    }

    [DebugOnlyFact(DisplayName = "Tooltip should pass its default text style down to widget spans")]
    public void TooltipShouldPassItsDefaultTextStyleDownToWidgetSpans()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        tester.PumpWidget(new MaterialApp(home: new Tooltip(
            key: tooltipKey,
            richMessage: new WidgetSpan(child: new Text(TooltipText)),
            child: new Container(width: 100.0, height: 100.0, color: MaterialColors.Green[500]))));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2));

        Finder defaultTextStyle = Find.Ancestor(
            of: Find.Text(TooltipText),
            matching: Find.ByType<DefaultTextStyle>());
        DefaultTextStyle textStyle = tester.Widget<DefaultTextStyle>(defaultTextStyle.First);
        Assert.Equal(MaterialColors.White, textStyle.Style.Color);
        Assert.Equal("Roboto", textStyle.Style.FontFamily);
        Assert.Equal(TextDecoration.None, textStyle.Style.Decoration);
        Assert.Equal(
            "((englishLike bodyMedium 2021).merge((blackMountainView bodyMedium).apply)).copyWith",
            textStyle.Style.DebugLabel);
    }

    [Fact(DisplayName = "Tooltip should apply provided text style to rich messages")]
    public void TooltipShouldApplyProvidedTextStyleToRichMessages()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        var expectedTextStyle = new TextStyle(Color: MaterialColors.Orange);
        tester.PumpWidget(new MaterialApp(home: new Tooltip(
            key: tooltipKey,
            richMessage: new TextSpan(text: TooltipText),
            textStyle: expectedTextStyle,
            child: new Container(width: 100.0, height: 100.0, color: MaterialColors.Green[500]))));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2));

        TextStyle textStyle = tester.Widget<Text>(Find.Text(TooltipText)).Style!;
        Finder defaultTextStyleFinder = Find.Ancestor(
            of: Find.Text(TooltipText),
            matching: Find.ByType<DefaultTextStyle>());
        TextStyle defaultTextStyle = tester.Widget<DefaultTextStyle>(defaultTextStyleFinder.First).Style;
        Assert.Same(expectedTextStyle, textStyle);
        Assert.Same(expectedTextStyle, defaultTextStyle);
    }

    [Fact(DisplayName = "Tooltip respects and prefers the given constraints over theme constraints")]
    public void TooltipRespectsAndPrefersTheGivenConstraintsOverThemeConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        var themeConstraints = BoxConstraints.TightFor(width: 300, height: 150);
        var tooltipConstraints = BoxConstraints.TightFor(width: 500, height: 250);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(Constraints: themeConstraints)),
            home: new Tooltip(
                key: tooltipKey,
                message: TooltipText,
                constraints: tooltipConstraints,
                padding: EdgeInsets.Zero,
                child: new ColoredBox(color: MaterialColors.Green))));

        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2));

        Finder textAncestors = Find.Ancestor(of: Find.Text(TooltipText), matching: Find.ByWidgetPredicate(_ => true));
        Assert.Equal(tooltipConstraints.Biggest, tester.Element(textAncestors.First).Size);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/169741.
    [Fact(DisplayName = "Tooltip does not show while transitioning from another route with secondary animation")]
    public void TooltipDoesNotShowWhileTransitioningFromAnotherRouteWithSecondaryAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        var observer = new TransitionDurationObserver();

        tester.PumpWidget(new MaterialApp(
            navigatorObservers: [observer],
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new TextButton(
                    onPressed: () => Navigator.Push(
                        context,
                        new CupertinoPageRoute<object?>(builder: context => new Scaffold(
                            appBar: new AppBar(leading: new Tooltip(message: "Hello", child: new Text("World"))),
                            body: new TextButton(
                                onPressed: () =>
                                {
                                    Navigator.Of(context).Push(new MaterialPageRoute<object?>(builder: _ =>
                                    {
                                        return new Scaffold(appBar: new AppBar(title: new Text("Third Page")));
                                    }));
                                },
                                child: new Text("Go to Third Page"))))),
                    child: new Text("Go to Second Page"));
            }))));

        Finds.OneWidget(Find.Text("Go to Second Page"));
        tester.Tap(Find.Text("Go to Second Page"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Go to Third Page"));

        tester.Tap(Find.Text("Go to Third Page"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Third Page"));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        tester.Tap(Find.ByType<BackButton>());
        observer.PumpPastTransition(tester);
        gesture.MoveTo(tester.GetCenter(Find.Text("World")));
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
    }

    /// This is a regression test for https://github.com/flutter/flutter/issues/168545
    [Fact(DisplayName = "The Tooltip on the ModalBottomSheet can still be displayed after showMenu.")]
    public void TheTooltipOnTheModalBottomSheetCanStillBeDisplayedAfterShowMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        var navigatorKey = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new MaterialApp(navigatorKey: navigatorKey, home: new Scaffold(body: new Placeholder())));
        MaterialBottomSheets.ShowModalBottomSheet<object?>(
            context: navigatorKey.CurrentContext!,
            builder: _ =>
            {
                return new Center(child: new Tooltip(message: "Hello", child: new Text("World")));
            });
        tester.PumpAndSettle();
        PopupMenus.ShowMenu<object?>(
            context: navigatorKey.CurrentContext!,
            items: [new PopupMenuItem<int>(value: 0, child: new Text("item 1"))],
            position: RelativeRect.Fill);
        tester.PumpAndSettle();
        navigatorKey.CurrentState!.Pop();
        tester.PumpAndSettle();
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.Text("World")));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Hello"));
        gesture.RemovePointer();
    }

    [Fact(DisplayName = "Custom tooltip positioning - positionDelegate parameter")]
    public void CustomTooltipPositioningPositionDelegateParameter()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new Tooltip(
            message: TooltipText,
            positionDelegate: context =>
            {
                // Align on top right of box with bottom left of tooltip.
                return new Offset(
                    context.Target.Dx + (context.TargetSize.Width / 2),
                    context.Target.Dy - (context.TargetSize.Height / 2) - context.TooltipSize.Height);
            },
            child: new SizedBox(width: 50, height: 50))))));

        tester.LongPress(Find.ByType<Tooltip>());
        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.OneWidget(Find.Text(TooltipText));

        Offset targetCenter = tester.GetCenter(Find.ByType<Tooltip>());
        Offset tooltipPosition = tester.GetTopLeft(FindTooltipContainer(TooltipText));

        // The tooltip should be positioned at target + (25, -25-32).
        Near(targetCenter.Dx + 25, tooltipPosition.Dx, 5.0);
        Near(targetCenter.Dy - 25 - 32, tooltipPosition.Dy, 5.0);
    }

    [Fact(DisplayName = "Tooltip should disappear even if mouse is hovering over the tooltip overlay")]
    public void TooltipShouldDisappearEvenIfMouseIsHoveringOverTheTooltipOverlay()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new Tooltip(
            message: TooltipText,
            child: new Text("Hover me")))));

        // Hover over the target widget.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);

        Finder targetFinder = Find.Text("Hover me");
        gesture.MoveTo(tester.GetCenter(targetFinder));
        tester.Pump();

        // Wait for the tooltip to actually appear.
        tester.Pump(Ms(100));
        Finds.OneWidget(Find.Text(TooltipText));

        // Move the mouse to the tooltip overlay.
        Finder tooltipOverlayFinder = Find.Text(TooltipText);
        gesture.MoveTo(tester.GetCenter(tooltipOverlayFinder));
        tester.PumpAndSettle();

        // Verify the tooltip overlay is no longer displayed.
        Finds.Nothing(Find.Text(TooltipText));
    }

    private static readonly string TooltipText = "TIP";

    private static Finder FindTooltipContainer(string tooltipText)
    {
        return Find.Ancestor(of: Find.Text(tooltipText), matching: Find.ByType<Container>());
    }

    private static void TestGestureTap(FrameworkDartTester tester, Finder tooltip)
    {
        tester.Tap(tooltip);
        tester.Pump(Ms(10));
    }
}
