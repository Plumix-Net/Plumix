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

// Dart parity source: material_ui/test/tooltip_theme_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class TooltipThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "TooltipThemeData copyWith, ==, hashCode basics")]
    public void TooltipThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new TooltipThemeData().CopyWith(), new TooltipThemeData());
        Assert.Equal(new TooltipThemeData().CopyWith().GetHashCode(), new TooltipThemeData().GetHashCode());
    }

    [Fact(DisplayName = "TooltipThemeData lerp special cases")]
    public void TooltipThemeDataLerpSpecialCases()
    {
        Assert.Null(TooltipThemeData.Lerp(null, null, 0));
        var data = new TooltipThemeData();
        Assert.True(ReferenceEquals(TooltipThemeData.Lerp(data, data, 0.5), data));

        var a = new TooltipThemeData(
            WaitDuration: Ms(100),
            ShowDuration: Ms(200),
            ExitDuration: Ms(300),
            TriggerMode: TooltipTriggerMode.Tap,
            EnableFeedback: true,
            IgnorePointer: true,
            ShowOnFocus: true);
        var b = new TooltipThemeData(
            WaitDuration: Ms(400),
            ShowDuration: Ms(500),
            ExitDuration: Ms(600),
            TriggerMode: TooltipTriggerMode.LongPress,
            EnableFeedback: false,
            IgnorePointer: false,
            ShowOnFocus: false);
        TooltipThemeData lerpedEarly = TooltipThemeData.Lerp(a, b, 0.25)!;
        Assert.Equal(a.WaitDuration, lerpedEarly.WaitDuration);
        Assert.Equal(a.ShowDuration, lerpedEarly.ShowDuration);
        Assert.Equal(a.ExitDuration, lerpedEarly.ExitDuration);
        Assert.Equal(a.TriggerMode, lerpedEarly.TriggerMode);
        Assert.Equal(a.EnableFeedback, lerpedEarly.EnableFeedback);
        Assert.Equal(a.IgnorePointer, lerpedEarly.IgnorePointer);
        Assert.Equal(a.ShowOnFocus, lerpedEarly.ShowOnFocus);

        TooltipThemeData lerpedLate = TooltipThemeData.Lerp(a, b, 0.75)!;
        Assert.Equal(b.WaitDuration, lerpedLate.WaitDuration);
        Assert.Equal(b.ShowDuration, lerpedLate.ShowDuration);
        Assert.Equal(b.ExitDuration, lerpedLate.ExitDuration);
        Assert.Equal(b.TriggerMode, lerpedLate.TriggerMode);
        Assert.Equal(b.EnableFeedback, lerpedLate.EnableFeedback);
        Assert.Equal(b.IgnorePointer, lerpedLate.IgnorePointer);
        Assert.Equal(b.ShowOnFocus, lerpedLate.ShowOnFocus);
    }

    [Fact(DisplayName = "TooltipThemeData defaults")]
    public void TooltipThemeDataDefaults()
    {
        var theme = new TooltipThemeData();
        Assert.Null(theme.Height);
        Assert.Null(theme.Constraints);
        Assert.Null(theme.Padding);
        Assert.Null(theme.VerticalOffset);
        Assert.Null(theme.PreferBelow);
        Assert.Null(theme.ExcludeFromSemantics);
        Assert.Null(theme.Decoration);
        Assert.Null(theme.TextStyle);
        Assert.Null(theme.TextAlign);
        Assert.Null(theme.WaitDuration);
        Assert.Null(theme.ShowDuration);
        Assert.Null(theme.ExitDuration);
        Assert.Null(theme.TriggerMode);
        Assert.Null(theme.EnableFeedback);
        Assert.Null(theme.IgnorePointer);
        Assert.Null(theme.ShowOnFocus);
    }

    [DebugOnlyFact(DisplayName = "Default TooltipThemeData debugFillProperties")]
    public void DefaultTooltipThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new TooltipThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "TooltipThemeData implements debugFillProperties")]
    public void TooltipThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        var wait = Ms(100);
        var show = Ms(200);
        var exit = Ms(100);
        TooltipTriggerMode triggerMode = TooltipTriggerMode.LongPress;
        bool enableFeedback = true;
        bool ignorePointer = false;
        new TooltipThemeData(
            Height: 15.0,
            Padding: EdgeInsets.All(20.0),
            VerticalOffset: 10.0,
            PreferBelow: false,
            ExcludeFromSemantics: true,
            Decoration: new BoxDecoration(Color: new Color(0xffffffff)),
            TextStyle: new TextStyle(Decoration: TextDecoration.Underline),
            TextAlign: TextAlign.Center,
            WaitDuration: wait,
            ShowDuration: show,
            ExitDuration: exit,
            TriggerMode: triggerMode,
            EnableFeedback: enableFeedback,
            IgnorePointer: ignorePointer,
            ShowOnFocus: true).DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            new List<string> {
                "height: 15.0",
                "padding: EdgeInsets.all(20.0)",
                "vertical offset: 10.0",
                "position: above",
                "semantics: excluded",
                $"decoration: BoxDecoration(color: {new Color(0xffffffff)})",
                "textStyle: TextStyle(inherit: true, decoration: TextDecoration.underline)",
                "textAlign: TextAlign.center",
                $"wait duration: {Diagnostics.DescribeValue(wait)}",
                $"show duration: {Diagnostics.DescribeValue(show)}",
                $"exit duration: {Diagnostics.DescribeValue(exit)}",
                $"triggerMode: {Diagnostics.DescribeValue(triggerMode)}",
                "enableFeedback: true",
                "ignorePointer: false",
                "showOnFocus: true"
             },
            description);
    }

    [Fact(DisplayName = "Tooltip verticalOffset, preferBelow; center prefer above fits - ThemeData.tooltipTheme")]
    public void TooltipVerticalOffsetPreferBelowCenterPreferAboveFitsThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(
                Height: 100.0,
                Padding: EdgeInsets.Zero,
                VerticalOffset: 100.0,
                PreferBelow: false)),
            home: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Stack(children: [
                        new Positioned(
                            left: 400.0,
                            top: 300.0,
                            child: new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink()))
                    ]);
                })
            ])));
        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        var tip = (RenderBox)tester.RenderObject<RenderObject>(Find.Text(TooltipText)).Parent!;
        Assert.Equal(100.0, tip.Size.Height);
        Assert.Equal(100.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(200.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Tooltip verticalOffset, preferBelow; center prefer above fits - TooltipTheme")]
    public void TooltipVerticalOffsetPreferBelowCenterPreferAboveFitsTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);

        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new TooltipTheme(
            data: new TooltipThemeData(
                Height: 100.0,
                Padding: EdgeInsets.Zero,
                VerticalOffset: 100.0,
                PreferBelow: false),
            child: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Stack(children: [
                        new Positioned(
                            left: 400.0,
                            top: 300.0,
                            child: new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink()))
                    ]);
                })
            ]))));
        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        var tip = (RenderBox)tester.RenderObject<RenderObject>(Find.Text(TooltipText)).Parent!;
        Assert.Equal(100.0, tip.Size.Height);
        Assert.Equal(100.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(200.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName =
        "Tooltip verticalOffset, preferBelow; center prefer above does not fit - ThemeData.tooltipTheme")]
    public void TooltipVerticalOffsetPreferBelowCenterPreferAboveDoesNotFitThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(
                Height: 190.0,
                Padding: EdgeInsets.Zero,
                VerticalOffset: 100.0,
                PreferBelow: false)),
            home: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Stack(children: [
                        new Positioned(
                            left: 400.0,
                            top: 299.0,
                            child: new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink()))
                    ]);
                })
            ])));
        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        // we try to put it here but it doesn't fit:
        // so we put it here:
        var tip = (RenderBox)tester.RenderObject<RenderObject>(Find.Text(TooltipText)).Parent!;
        Assert.Equal(190.0, tip.Size.Height);
        Assert.Equal(399.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(589.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Tooltip verticalOffset, preferBelow; center prefer above does not fit - TooltipTheme")]
    public void TooltipVerticalOffsetPreferBelowCenterPreferAboveDoesNotFitTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);

        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new TooltipTheme(
            data: new TooltipThemeData(
                Height: 190.0,
                Padding: EdgeInsets.Zero,
                VerticalOffset: 100.0,
                PreferBelow: false),
            child: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Stack(children: [
                        new Positioned(
                            left: 400.0,
                            top: 299.0,
                            child: new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink()))
                    ]);
                })
            ]))));
        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        // we try to put it here but it doesn't fit:
        // so we put it here:
        var tip = (RenderBox)tester.RenderObject<RenderObject>(Find.Text(TooltipText)).Parent!;
        Assert.Equal(190.0, tip.Size.Height);
        Assert.Equal(399.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(589.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Tooltip verticalOffset, preferBelow; center preferBelow fits - ThemeData.tooltipTheme")]
    public void TooltipVerticalOffsetPreferBelowCenterPreferBelowFitsThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(
                Height: 190.0,
                Padding: EdgeInsets.Zero,
                VerticalOffset: 100.0,
                PreferBelow: true)),
            home: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Stack(children: [
                        new Positioned(
                            left: 400.0,
                            top: 300.0,
                            child: new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink()))
                    ]);
                })
            ])));
        key.CurrentState!.EnsureTooltipVisible();
        tester.PumpAndSettle(); // faded in, show timer started (and at 0.0)

        var tip = (RenderBox)tester.RenderObject<RenderObject>(Find.Text(TooltipText)).Parent!;
        Assert.Equal(190.0, tip.Size.Height);
        Assert.Equal(400.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(590.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Tooltip verticalOffset, preferBelow; center prefer below fits - TooltipTheme")]
    public void TooltipVerticalOffsetPreferBelowCenterPreferBelowFitsTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);

        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new TooltipTheme(
            data: new TooltipThemeData(
                Height: 190.0,
                Padding: EdgeInsets.Zero,
                VerticalOffset: 100.0,
                PreferBelow: true),
            child: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Stack(children: [
                        new Positioned(
                            left: 400.0,
                            top: 300.0,
                            child: new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink()))
                    ]);
                })
            ]))));
        key.CurrentState!.EnsureTooltipVisible();
        tester.PumpAndSettle(); // faded in, show timer started (and at 0.0)

        var tip = (RenderBox)tester.RenderObject<RenderObject>(Find.Text(TooltipText)).Parent!;
        Assert.Equal(190.0, tip.Size.Height);
        Assert.Equal(400.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(590.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Tooltip margin - ThemeData")]
    public void TooltipMarginThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);

        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new Theme(
                    data: new ThemeData(tooltipTheme: new TooltipThemeData(
                        Padding: EdgeInsets.Zero,
                        Margin: EdgeInsets.All(CustomPaddingValue))),
                    child: new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink()));
            })
        ])));
        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        var tip = (RenderBox)tester.RenderObject<RenderObject>(
            Find.Text(TooltipText)).Parent!.Parent!.Parent!.Parent!.Parent!;
        RenderBox tooltipContent = tester.RenderObject<RenderBox>(Find.Text(TooltipText));

        Offset topLeftTipInGlobal = tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero));
        Offset topLeftTooltipContentInGlobal = tooltipContent.LocalToGlobal(tooltipContent.Size.TopLeft(Offset.Zero));
        Assert.Equal(topLeftTipInGlobal.Dx + CustomPaddingValue, topLeftTooltipContentInGlobal.Dx);
        Assert.Equal(topLeftTipInGlobal.Dy + CustomPaddingValue, topLeftTooltipContentInGlobal.Dy);

        Offset topRightTipInGlobal = tip.LocalToGlobal(tip.Size.TopRight(Offset.Zero));
        Offset topRightTooltipContentInGlobal = tooltipContent.LocalToGlobal(tooltipContent.Size.TopRight(Offset.Zero));
        Assert.Equal(topRightTipInGlobal.Dx - CustomPaddingValue, topRightTooltipContentInGlobal.Dx);
        Assert.Equal(topRightTipInGlobal.Dy + CustomPaddingValue, topRightTooltipContentInGlobal.Dy);

        Offset bottomLeftTipInGlobal = tip.LocalToGlobal(tip.Size.BottomLeft(Offset.Zero));
        Offset bottomLeftTooltipContentInGlobal = tooltipContent.LocalToGlobal(
            tooltipContent.Size.BottomLeft(Offset.Zero));
        Assert.Equal(bottomLeftTipInGlobal.Dx + CustomPaddingValue, bottomLeftTooltipContentInGlobal.Dx);
        Assert.Equal(bottomLeftTipInGlobal.Dy - CustomPaddingValue, bottomLeftTooltipContentInGlobal.Dy);

        Offset bottomRightTipInGlobal = tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero));
        Offset bottomRightTooltipContentInGlobal = tooltipContent.LocalToGlobal(
            tooltipContent.Size.BottomRight(Offset.Zero));
        Assert.Equal(bottomRightTipInGlobal.Dx - CustomPaddingValue, bottomRightTooltipContentInGlobal.Dx);
        Assert.Equal(bottomRightTipInGlobal.Dy - CustomPaddingValue, bottomRightTooltipContentInGlobal.Dy);
    }

    [Fact(DisplayName = "Tooltip margin - TooltipTheme")]
    public void TooltipMarginTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new TooltipTheme(
                    data: new TooltipThemeData(Padding: EdgeInsets.Zero, Margin: EdgeInsets.All(CustomPaddingValue)),
                    child: new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink()));
            })
        ])));
        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        var tip = (RenderBox)tester.RenderObject<RenderObject>(
            Find.Text(TooltipText)).Parent!.Parent!.Parent!.Parent!.Parent!;
        RenderBox tooltipContent = tester.RenderObject<RenderBox>(Find.Text(TooltipText));

        Offset topLeftTipInGlobal = tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero));
        Offset topLeftTooltipContentInGlobal = tooltipContent.LocalToGlobal(tooltipContent.Size.TopLeft(Offset.Zero));
        Assert.Equal(topLeftTipInGlobal.Dx + CustomPaddingValue, topLeftTooltipContentInGlobal.Dx);
        Assert.Equal(topLeftTipInGlobal.Dy + CustomPaddingValue, topLeftTooltipContentInGlobal.Dy);

        Offset topRightTipInGlobal = tip.LocalToGlobal(tip.Size.TopRight(Offset.Zero));
        Offset topRightTooltipContentInGlobal = tooltipContent.LocalToGlobal(tooltipContent.Size.TopRight(Offset.Zero));
        Assert.Equal(topRightTipInGlobal.Dx - CustomPaddingValue, topRightTooltipContentInGlobal.Dx);
        Assert.Equal(topRightTipInGlobal.Dy + CustomPaddingValue, topRightTooltipContentInGlobal.Dy);

        Offset bottomLeftTipInGlobal = tip.LocalToGlobal(tip.Size.BottomLeft(Offset.Zero));
        Offset bottomLeftTooltipContentInGlobal = tooltipContent.LocalToGlobal(
            tooltipContent.Size.BottomLeft(Offset.Zero));
        Assert.Equal(bottomLeftTipInGlobal.Dx + CustomPaddingValue, bottomLeftTooltipContentInGlobal.Dx);
        Assert.Equal(bottomLeftTipInGlobal.Dy - CustomPaddingValue, bottomLeftTooltipContentInGlobal.Dy);

        Offset bottomRightTipInGlobal = tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero));
        Offset bottomRightTooltipContentInGlobal = tooltipContent.LocalToGlobal(
            tooltipContent.Size.BottomRight(Offset.Zero));
        Assert.Equal(bottomRightTipInGlobal.Dx - CustomPaddingValue, bottomRightTooltipContentInGlobal.Dx);
        Assert.Equal(bottomRightTipInGlobal.Dy - CustomPaddingValue, bottomRightTooltipContentInGlobal.Dy);
    }

    [Fact(DisplayName = "Tooltip message textStyle - ThemeData.tooltipTheme")]
    public void TooltipMessageTextStyleThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(TextStyle: new TextStyle(
                Color: MaterialColors.Orange,
                Decoration: TextDecoration.Underline))),
            home: new Tooltip(
                key: key,
                message: TooltipText,
                child: new Container(width: 100.0, height: 100.0, color: MaterialColors.Green[500]))));
        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        TextStyle textStyle = tester.Widget<Text>(Find.Text(TooltipText)).Style!;
        Assert.Equal(MaterialColors.Orange, textStyle.Color);
        Assert.Null(textStyle.FontFamily);
        Assert.Equal(TextDecoration.Underline, textStyle.Decoration);
    }

    [Fact(DisplayName = "Material2 - Tooltip decoration - ThemeData.tooltipTheme")]
    public void Material2TooltipDecorationThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);
        Decoration customDecoration = new ShapeDecoration(Shape: new StadiumBorder(), Color: new Color(0x80800000));
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                tooltipTheme: new TooltipThemeData(Decoration: customDecoration)),
            home: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink());
                })
            ])));
        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        var tip = (RenderBox)tester.RenderObject<RenderObject>(Find.Text(TooltipText)).Parent!.Parent!.Parent!.Parent!;

        Assert.Equal(32.0, tip.Size.Height);
        Assert.Equal(74.0, tip.Size.Width);
        PaintAssert.Paints(tip, PaintPattern.Paints.RRect(color: new Color(0x80800000)));
    }

    [Fact(DisplayName = "Material3 - Tooltip decoration - ThemeData.tooltipTheme")]
    public void Material3TooltipDecorationThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);
        Decoration customDecoration = new ShapeDecoration(Shape: new StadiumBorder(), Color: new Color(0x80800000));
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(Decoration: customDecoration)),
            home: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink());
                })
            ])));
        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        var tip = (RenderBox)tester.RenderObject<RenderObject>(Find.Text(TooltipText)).Parent!.Parent!.Parent!.Parent!;

        Assert.Equal(32.0, tip.Size.Height);
        Assert.Equal(74.75, tip.Size.Width);
        PaintAssert.Paints(tip, PaintPattern.Paints.RRect(color: new Color(0x80800000)));
    }

    [Fact(DisplayName = "Material2 - Tooltip decoration - TooltipTheme")]
    public void Material2TooltipDecorationTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);
        Decoration customDecoration = new ShapeDecoration(Shape: new StadiumBorder(), Color: new Color(0x80800000));

        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new TooltipTheme(
                data: new TooltipThemeData(Decoration: customDecoration),
                child: new Overlay(initialEntries: [
                    entry = new OverlayEntry(builder: _ =>
                    {
                        return new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink());
                    })
                ]))));
        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        var tip = (RenderBox)tester.RenderObject<RenderObject>(Find.Text(TooltipText)).Parent!.Parent!.Parent!.Parent!;

        Assert.Equal(32.0, tip.Size.Height);
        Assert.Equal(74.0, tip.Size.Width);
        PaintAssert.Paints(tip, PaintPattern.Paints.RRect(color: new Color(0x80800000)));
    }

    [Fact(DisplayName = "Material3 - Tooltip decoration - TooltipTheme")]
    public void Material3TooltipDecorationTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);
        Decoration customDecoration = new ShapeDecoration(Shape: new StadiumBorder(), Color: new Color(0x80800000));

        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new TooltipTheme(
            data: new TooltipThemeData(Decoration: customDecoration),
            child: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Tooltip(key: key, message: TooltipText, child: SizedBox.Shrink());
                })
            ]))));
        key.CurrentState!.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2)); // faded in, show timer started (and at 0.0)

        var tip = (RenderBox)tester.RenderObject<RenderObject>(Find.Text(TooltipText)).Parent!.Parent!.Parent!.Parent!;

        Assert.Equal(32.0, tip.Size.Height);
        Assert.Equal(74.75, tip.Size.Width);
        PaintAssert.Paints(tip, PaintPattern.Paints.RRect(color: new Color(0x80800000)));
    }

    [Fact(DisplayName = "Tooltip height and padding - ThemeData.tooltipTheme")]
    public void TooltipHeightAndPaddingThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);
        double customTooltipHeight = 100.0;
        double customPaddingVal = 20.0;

        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(
                Height: customTooltipHeight,
                Padding: EdgeInsets.All(customPaddingVal))),
            home: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Tooltip(key: key, message: TooltipText);
                })
            ])));
        key.CurrentState!.EnsureTooltipVisible();
        tester.PumpAndSettle();

        RenderBox tip = tester.RenderObject<RenderBox>(Find.Ancestor(
            of: Find.Text(TooltipText),
            matching: Find.ByType<Padding>().First));
        RenderBox content = tester.RenderObject<RenderBox>(Find.Ancestor(
            of: Find.Text(TooltipText),
            matching: Find.ByType<Center>()));

        Assert.Equal(customTooltipHeight, tip.Size.Height);
        Assert.Equal(customTooltipHeight - 2 * customPaddingVal, content.Size.Height);
        Assert.Equal(tip.Size.Width - 2 * customPaddingVal, content.Size.Width);
    }

    [Fact(DisplayName = "Tooltip height and padding - TooltipTheme")]
    public void TooltipHeightAndPaddingTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<TooltipState>(null);
        double customTooltipHeight = 100.0;
        double customPaddingValue = 20.0;
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));

        tester.PumpWidget(new MaterialApp(home: new TooltipTheme(
            data: new TooltipThemeData(Height: customTooltipHeight, Padding: EdgeInsets.All(customPaddingValue)),
            child: new Overlay(initialEntries: [
                entry = new OverlayEntry(builder: _ =>
                {
                    return new Tooltip(key: key, message: TooltipText);
                })
            ]))));
        key.CurrentState!.EnsureTooltipVisible();
        tester.PumpAndSettle();

        RenderBox tip = tester.RenderObject<RenderBox>(Find.Ancestor(
            of: Find.Text(TooltipText),
            matching: Find.ByType<Padding>().First));
        RenderBox content = tester.RenderObject<RenderBox>(Find.Ancestor(
            of: Find.Text(TooltipText),
            matching: Find.ByType<Center>()));

        Assert.Equal(customTooltipHeight, tip.Size.Height);
        Assert.Equal(customTooltipHeight - 2 * customPaddingValue, content.Size.Height);
        Assert.Equal(tip.Size.Width - 2 * customPaddingValue, content.Size.Width);
    }

    [Fact(DisplayName = "Tooltip waitDuration - ThemeData.tooltipTheme")]
    public void TooltipWaitDurationThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var customWaitDuration = Ms(500);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new MaterialApp(home: new Theme(
            data: new ThemeData(tooltipTheme: new TooltipThemeData(WaitDuration: customWaitDuration)),
            child: new Center(child: new Tooltip(
                message: TooltipText,
                child: new SizedBox(width: 100.0, height: 100.0))))));

        Finder tooltip = Find.ByType<Tooltip>();
        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        tester.Pump(Ms(250));
        Finds.Nothing(Find.Text(TooltipText)); // Should not appear yet
        tester.Pump(Ms(250));
        Finds.OneWidget(Find.Text(TooltipText)); // Should appear after customWaitDuration

        gesture.MoveTo(Offset.Zero);
        tester.Pump();

        // Wait for it to disappear.
        tester.Pump(Ms(100)); // Should disappear after default exitDuration
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip waitDuration - TooltipTheme")]
    public void TooltipWaitDurationTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var customWaitDuration = Ms(500);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new MaterialApp(home: new TooltipTheme(
            data: new TooltipThemeData(WaitDuration: customWaitDuration),
            child: new Center(child: new Tooltip(
                message: TooltipText,
                child: new SizedBox(width: 100.0, height: 100.0))))));

        Finder tooltip = Find.ByType<Tooltip>();
        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        tester.Pump(Ms(250));
        Finds.Nothing(Find.Text(TooltipText)); // Should not appear yet
        tester.Pump(Ms(250));
        Finds.OneWidget(Find.Text(TooltipText)); // Should appear after customWaitDuration

        gesture.MoveTo(Offset.Zero);
        tester.Pump();

        // Wait for it to disappear.
        tester.Pump(Ms(100)); // Should disappear after default exitDuration
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip showDuration - ThemeData.tooltipTheme")]
    public void TooltipShowDurationThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var customShowDuration = Ms(3000);
        tester.PumpWidget(new MaterialApp(home: new Theme(
            data: new ThemeData(tooltipTheme: new TooltipThemeData(ShowDuration: customShowDuration)),
            child: new Center(child: new Tooltip(
                message: TooltipText,
                child: new SizedBox(width: 100.0, height: 100.0))))));

        Finder tooltip = Find.ByType<Tooltip>();
        TestGesture gesture = tester.StartGesture(tester.GetCenter(tooltip), PointerDeviceKind.Touch);
        tester.Pump();
        tester.Pump(GestureConstants.LongPressTimeout);
        gesture.Up();
        Finds.OneWidget(Find.Text(TooltipText));
        tester.Pump();
        tester.Pump(Ms(2000)); // Tooltip should remain
        Finds.OneWidget(Find.Text(TooltipText));
        tester.Pump(Ms(1000));
        tester.PumpAndSettle(); // Tooltip should fade out after
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip showDuration - TooltipTheme")]
    public void TooltipShowDurationTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var customShowDuration = Ms(3000);
        tester.PumpWidget(new MaterialApp(home: new TooltipTheme(
            data: new TooltipThemeData(ShowDuration: customShowDuration),
            child: new Center(child: new Tooltip(
                message: TooltipText,
                child: new SizedBox(width: 100.0, height: 100.0))))));

        Finder tooltip = Find.ByType<Tooltip>();
        TestGesture gesture = tester.StartGesture(tester.GetCenter(tooltip), PointerDeviceKind.Touch);
        tester.Pump();
        tester.Pump(GestureConstants.LongPressTimeout);
        gesture.Up();
        Finds.OneWidget(Find.Text(TooltipText));
        tester.Pump();
        tester.Pump(Ms(2000)); // Tooltip should remain
        Finds.OneWidget(Find.Text(TooltipText));
        tester.Pump(Ms(1000));
        tester.PumpAndSettle(); // Tooltip should fade out after
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip exitDuration - ThemeData.tooltipTheme")]
    public void TooltipExitDurationThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var customExitDuration = Ms(500);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new MaterialApp(home: new Theme(
            data: new ThemeData(tooltipTheme: new TooltipThemeData(ExitDuration: customExitDuration)),
            child: new Center(child: new Tooltip(
                message: TooltipText,
                child: new SizedBox(width: 100.0, height: 100.0))))));

        Finder tooltip = Find.ByType<Tooltip>();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        Finds.OneWidget(Find.Text(TooltipText));

        gesture.MoveTo(Offset.Zero);
        tester.Pump(Ms(200));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(TooltipText));

        // Wait for it to disappear.
        tester.Pump(customExitDuration);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip exitDuration - TooltipTheme")]
    public void TooltipExitDurationTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var customExitDuration = Ms(500);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new MaterialApp(home: new TooltipTheme(
            data: new TooltipThemeData(ExitDuration: customExitDuration),
            child: new Center(child: new Tooltip(
                message: TooltipText,
                child: new SizedBox(width: 100.0, height: 100.0))))));

        Finder tooltip = Find.ByType<Tooltip>();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        Finds.OneWidget(Find.Text(TooltipText));

        gesture.MoveTo(Offset.Zero);
        tester.Pump(Ms(200));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(TooltipText));

        // Wait for it to disappear.
        tester.Pump(customExitDuration);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip triggerMode - ThemeData.triggerMode")]
    public void TooltipTriggerModeThemeDataTriggerMode()
    {
        using FrameworkDartTester tester = CreateTester();
        TooltipTriggerMode triggerMode = TooltipTriggerMode.Tap;
        tester.PumpWidget(new MaterialApp(home: new Theme(
            data: new ThemeData(tooltipTheme: new TooltipThemeData(TriggerMode: triggerMode)),
            child: new Center(child: new Tooltip(
                message: TooltipText,
                child: new SizedBox(width: 100.0, height: 100.0))))));

        Finder tooltip = Find.ByType<Tooltip>();
        TestGesture gesture = tester.StartGesture(tester.GetCenter(tooltip), PointerDeviceKind.Touch);
        gesture.Up();
        tester.Pump();
        Finds.OneWidget(Find.Text(TooltipText)); // Tooltip should show immediately after tap
    }

    [Fact(DisplayName = "Semantics included by default - ThemeData.tooltipTheme")]
    public void SemanticsIncludedByDefaultThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(),
            home: new Center(child: new Tooltip(message: "Foo", child: new Text("Bar")))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(children: [
                        new TestSemantics(
                            flags: SemanticsFlags.ScopesRoute,
                            children: [
                                new TestSemantics(tooltip: "Foo", label: "Bar", textDirection: TextDirection.Ltr)
                            ])
                    ])
                ])
            ]),
            ignoreRect: true,
            ignoreId: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics included by default - TooltipTheme")]
    public void SemanticsIncludedByDefaultTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new TooltipTheme(
            data: new TooltipThemeData(),
            child: new Center(child: new Tooltip(message: "Foo", child: new Text("Bar"))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(children: [
                        new TestSemantics(
                            flags: SemanticsFlags.ScopesRoute,
                            children: [
                                new TestSemantics(tooltip: "Foo", label: "Bar", textDirection: TextDirection.Ltr)
                            ])
                    ])
                ])
            ]),
            ignoreRect: true,
            ignoreId: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics excluded - ThemeData.tooltipTheme")]
    public void SemanticsExcludedThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(ExcludeFromSemantics: true)),
            home: new Center(child: new Tooltip(message: "Foo", child: new Text("Bar")))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(children: [
                        new TestSemantics(
                            flags: SemanticsFlags.ScopesRoute,
                            children: [new TestSemantics(label: "Bar", textDirection: TextDirection.Ltr)])
                    ])
                ])
            ]),
            ignoreRect: true,
            ignoreId: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics excluded - TooltipTheme")]
    public void SemanticsExcludedTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new TooltipTheme(
            data: new TooltipThemeData(ExcludeFromSemantics: true),
            child: new Center(child: new Tooltip(message: "Foo", child: new Text("Bar"))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(children: [
                        new TestSemantics(
                            flags: SemanticsFlags.ScopesRoute,
                            children: [new TestSemantics(label: "Bar", textDirection: TextDirection.Ltr)])
                    ])
                ])
            ]),
            ignoreRect: true,
            ignoreId: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "has semantic events by default - ThemeData.tooltipTheme")]
    public void HasSemanticEventsByDefaultThemeDataTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        List<object?> semanticEvents = [];
        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            message =>
            {
                semanticEvents.Add(message);
            });
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(),
            home: new Center(child: new Tooltip(
                message: "Foo",
                child: new Container(width: 100.0, height: 100.0, color: MaterialColors.Green[500])))));

        tester.LongPress(Find.ByType<Tooltip>());
        RenderObject @object = tester.FirstRenderObject<RenderObject>(Find.ByType<Tooltip>());

        ExpectTooltipSemanticEvents(semanticEvents, FindDebugSemantics(@object).Id);
        semantics.Dispose();
        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            null);
    }

    [DebugOnlyFact(DisplayName = "has semantic events by default - TooltipTheme")]
    public void HasSemanticEventsByDefaultTooltipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        List<object?> semanticEvents = [];
        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            message =>
            {
                semanticEvents.Add(message);
            });
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new TooltipTheme(
            data: new TooltipThemeData(),
            child: new Center(child: new Tooltip(
                message: "Foo",
                child: new Container(width: 100.0, height: 100.0, color: MaterialColors.Green[500]))))));

        tester.LongPress(Find.ByType<Tooltip>());
        RenderObject @object = tester.FirstRenderObject<RenderObject>(Find.ByType<Tooltip>());

        ExpectTooltipSemanticEvents(semanticEvents, FindDebugSemantics(@object).Id);
        semantics.Dispose();
        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            null);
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

    [Fact(DisplayName = "Tooltip respects constraints from the ambient theme")]
    public void TooltipRespectsConstraintsFromTheAmbientTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        var themeConstraints = BoxConstraints.TightFor(width: 300, height: 150);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(Constraints: themeConstraints)),
            home: new Tooltip(
                key: tooltipKey,
                message: TooltipText,
                padding: EdgeInsets.Zero,
                child: new ColoredBox(color: MaterialColors.Green))));

        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2));

        Finder textAncestors = Find.Ancestor(of: Find.Text(TooltipText), matching: Find.ByWidgetPredicate(_ => true));
        Assert.Equal(themeConstraints.Biggest, tester.Element(textAncestors.First).Size);
    }

    [Fact(DisplayName = "Tooltip respects ignorePointer from the ambient theme")]
    public void TooltipRespectsIgnorePointerFromTheAmbientTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(IgnorePointer: false)),
            home: new Tooltip(key: tooltipKey, message: TooltipText, child: new SizedBox(width: 100, height: 100))));

        RawTooltip rawTooltip = tester.Widget<RawTooltip>(Find.ByType<RawTooltip>());
        Assert.False(rawTooltip.IgnorePointer);
    }

    private static readonly string TooltipText = "TIP";

    private static readonly double CustomPaddingValue = 10.0;

    private static SemanticsNode FindDebugSemantics(RenderObject @object)
    {
        return @object.DebugSemantics ?? FindDebugSemantics(@object.Parent!);
    }
}
