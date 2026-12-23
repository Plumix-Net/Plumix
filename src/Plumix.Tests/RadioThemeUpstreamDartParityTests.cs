using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/radio_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class RadioThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Finder FindRadio() => Find.ByWidgetPredicate(widget => widget is Radio<int>);

    private static TestGesture PointGestureToRadio(FrameworkDartTester tester)
    {
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(FindRadio()));
        return gesture;
    }

    private static RenderObject GetRadioMaterial(FrameworkDartTester tester) =>
        (RenderObject)Material.Material.Of(tester.Element(FindRadio()));

    [Fact(DisplayName = "RadioThemeData copyWith, ==, hashCode basics")]
    public void RadioThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new RadioThemeData().CopyWith(), new RadioThemeData());
        Assert.Equal(new RadioThemeData().CopyWith().GetHashCode(), new RadioThemeData().GetHashCode());
    }

    [Fact(DisplayName = "RadioThemeData lerp special cases")]
    public void RadioThemeDataLerpSpecialCases()
    {
        Assert.Equal(new RadioThemeData(), RadioThemeData.Lerp(null, null, 0));
        var data = new RadioThemeData();
        Assert.Same(data, RadioThemeData.Lerp(data, data, 0.5));
    }

    [Fact(DisplayName = "RadioThemeData defaults")]
    public void RadioThemeDataDefaults()
    {
        var themeData = new RadioThemeData();
        Assert.Null(themeData.MouseCursor);
        Assert.Null(themeData.FillColor);
        Assert.Null(themeData.OverlayColor);
        Assert.Null(themeData.SplashRadius);
        Assert.Null(themeData.MaterialTapTargetSize);
        Assert.Null(themeData.VisualDensity);
        Assert.Null(themeData.BackgroundColor);
        Assert.Null(themeData.Side);
        Assert.Null(themeData.InnerRadius);

        var theme = new RadioTheme(data: new RadioThemeData(), child: new SizedBox());
        Assert.Null(theme.Data.MouseCursor);
        Assert.Null(theme.Data.FillColor);
        Assert.Null(theme.Data.OverlayColor);
        Assert.Null(theme.Data.SplashRadius);
        Assert.Null(theme.Data.MaterialTapTargetSize);
        Assert.Null(theme.Data.VisualDensity);
        Assert.Null(theme.Data.BackgroundColor);
        Assert.Null(theme.Data.Side);
        Assert.Null(theme.Data.InnerRadius);
    }

    [DebugOnlyFact(DisplayName = "Default RadioThemeData debugFillProperties")]
    public void DefaultRadioThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new RadioThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "RadioThemeData implements debugFillProperties")]
    public void RadioThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new RadioThemeData(
            MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(SystemMouseCursors.Click),
            FillColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff0)),
            OverlayColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff1)),
            SplashRadius: 1.0,
            MaterialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            VisualDensity: VisualDensity.Standard,
            BackgroundColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff2)),
            Side: new BorderSide(color: new Color(0xfffffff3), width: 2),
            InnerRadius: new WidgetStatePropertyAll<double?>(5.0)).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            [
                "mouseCursor: WidgetStatePropertyAll(SystemMouseCursor(click))",
                $"fillColor: WidgetStatePropertyAll({new Color(0xfffffff0)})",
                $"overlayColor: WidgetStatePropertyAll({new Color(0xfffffff1)})",
                "splashRadius: 1.0",
                "materialTapTargetSize: MaterialTapTargetSize.shrinkWrap",
                "visualDensity: VisualDensity#00000(h: 0.0, v: 0.0)",
                $"backgroundColor: WidgetStatePropertyAll({new Color(0xfffffff2)})",
                $"side: BorderSide(color: {new Color(0xfffffff3)}, width: 2.0)",
                "innerRadius: WidgetStatePropertyAll(5.0)",
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes).ToList());
    }

    [DebugOnlyFact(DisplayName = "Radio is themeable")]
    public void RadioIsThemeable()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        MouseCursor mouseCursor = SystemMouseCursors.Text;
        var defaultFillColor = new Color(0xfffffff0);
        var selectedFillColor = new Color(0xfffffff1);
        var focusOverlayColor = new Color(0xfffffff2);
        var hoverOverlayColor = new Color(0xfffffff3);
        var defaultBackgroundColor = new Color(0xfffffff4);
        var selectedBackgroundColor = new Color(0xfffffff5);
        const double splashRadius = 1.0;
        MaterialTapTargetSize materialTapTargetSize = MaterialTapTargetSize.ShrinkWrap;
        var visualDensity = new VisualDensity(horizontal: 1, vertical: 1);
        const double innerRadius = 5.0;

        Widget BuildRadio(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: new ThemeData(
                radioTheme: new RadioThemeData(
                    MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(mouseCursor),
                    FillColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedFillColor;
                        }

                        return defaultFillColor;
                    }),
                    OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Focused))
                        {
                            return focusOverlayColor;
                        }

                        if (states.Contains(WidgetState.Hovered))
                        {
                            return hoverOverlayColor;
                        }

                        return null;
                    }),
                    SplashRadius: splashRadius,
                    MaterialTapTargetSize: materialTapTargetSize,
                    VisualDensity: visualDensity,
                    BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedBackgroundColor;
                        }

                        return defaultBackgroundColor;
                    }),
                    InnerRadius: new WidgetStatePropertyAll<double?>(innerRadius))),
            home: new Scaffold(
                body: new Radio<int>(
                    onChanged: value => { },
                    value: selected ? 1 : 0,
                    groupValue: 1,
                    autofocus: autofocus)));

        // Radio.
        tester.PumpWidget(BuildRadio());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints.Circle(color: defaultBackgroundColor).Circle(color: defaultFillColor));
        // Size from MaterialTapTargetSize.shrinkWrap with added VisualDensity.
        Assert.Equal(new Size(40.0, 40.0) + visualDensity.BaseSizeAdjustment, tester.GetSize(FindRadio()));

        // Selected radio.
        tester.PumpWidget(BuildRadio(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints
                .Circle(color: selectedBackgroundColor)
                .Circle(color: selectedFillColor)
                .Circle(color: selectedFillColor, radius: innerRadius));

        // Radio with hover.
        tester.PumpWidget(BuildRadio());
        TestGesture gesture = PointGestureToRadio(tester);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetRadioMaterial(tester), PaintPattern.Paints.Circle(color: hoverOverlayColor));
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));

        // Radio with focus.
        tester.PumpWidget(BuildRadio(autofocus: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints.Circle(color: focusOverlayColor, radius: splashRadius));
    }

    [Fact(DisplayName = "Radio side is themeable")]
    public void RadioSideIsThemeable()
    {
        using FrameworkDartTester tester = CreateTester();
        var defaultSide = new BorderSide(color: new Color(0xfffffff0), width: 2.0);
        var selectedSide = new BorderSide(color: new Color(0xfffffff1), width: 3.0);

        Widget BuildRadio(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: new ThemeData(
                radioTheme: new RadioThemeData(
                    Side: WidgetStateBorderSide.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedSide;
                        }

                        return defaultSide;
                    }))),
            home: new Scaffold(
                body: new Radio<int>(
                    onChanged: value => { },
                    value: selected ? 1 : 0,
                    groupValue: 1,
                    autofocus: autofocus)));

        // Radio.
        tester.PumpWidget(BuildRadio());
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: defaultSide.Color, strokeWidth: defaultSide.Width));

        // Selected radio.
        tester.PumpWidget(BuildRadio(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: selectedSide.Color, strokeWidth: selectedSide.Width));
    }

    [DebugOnlyFact(DisplayName = "Radio properties are taken over the theme values")]
    public void RadioPropertiesAreTakenOverTheThemeValues()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        MouseCursor themeMouseCursor = SystemMouseCursors.Click;
        var themeDefaultFillColor = new Color(0xfffffff0);
        var themeSelectedFillColor = new Color(0xfffffff1);
        var themeFocusOverlayColor = new Color(0xfffffff2);
        var themeHoverOverlayColor = new Color(0xfffffff3);
        var themeDefaultBackgroundColor = new Color(0xfffffff4);
        var themeSelectedBackgroundColor = new Color(0xfffffff5);
        const double themeSplashRadius = 1.0;
        MaterialTapTargetSize themeMaterialTapTargetSize = MaterialTapTargetSize.Padded;
        VisualDensity themeVisualDensity = VisualDensity.Standard;
        const double themeInnerRadius = 5.0;

        MouseCursor mouseCursor = SystemMouseCursors.Text;
        var defaultFillColor = new Color(0xeffffff0);
        var selectedFillColor = new Color(0xeffffff1);
        var focusColor = new Color(0xeffffff2);
        var hoverColor = new Color(0xeffffff3);
        var defaultBackgroundColor = new Color(0xeffffff4);
        var selectedBackgroundColor = new Color(0xeffffff5);
        const double splashRadius = 2.0;
        MaterialTapTargetSize materialTapTargetSize = MaterialTapTargetSize.ShrinkWrap;
        var visualDensity = new VisualDensity(horizontal: 1, vertical: 1);
        const double innerRadius = 6.0;

        Widget BuildRadio(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: new ThemeData(
                radioTheme: new RadioThemeData(
                    MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(themeMouseCursor),
                    FillColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return themeSelectedFillColor;
                        }

                        return themeDefaultFillColor;
                    }),
                    OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Focused))
                        {
                            return themeFocusOverlayColor;
                        }

                        if (states.Contains(WidgetState.Hovered))
                        {
                            return themeHoverOverlayColor;
                        }

                        return null;
                    }),
                    SplashRadius: themeSplashRadius,
                    MaterialTapTargetSize: themeMaterialTapTargetSize,
                    VisualDensity: themeVisualDensity,
                    BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return themeSelectedBackgroundColor;
                        }

                        return themeDefaultBackgroundColor;
                    }),
                    InnerRadius: new WidgetStatePropertyAll<double?>(themeInnerRadius))),
            home: new Scaffold(
                body: new Radio<int>(
                    onChanged: value => { },
                    value: selected ? 0 : 1,
                    groupValue: 0,
                    autofocus: autofocus,
                    mouseCursor: mouseCursor,
                    fillColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedFillColor;
                        }

                        return defaultFillColor;
                    }),
                    focusColor: focusColor,
                    hoverColor: hoverColor,
                    splashRadius: splashRadius,
                    materialTapTargetSize: materialTapTargetSize,
                    visualDensity: visualDensity,
                    backgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedBackgroundColor;
                        }

                        return defaultBackgroundColor;
                    }),
                    innerRadius: new WidgetStatePropertyAll<double?>(innerRadius))));

        // Radio.
        tester.PumpWidget(BuildRadio());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints.Circle(color: defaultBackgroundColor).Circle(color: defaultFillColor));
        // Size from MaterialTapTargetSize.shrinkWrap with added VisualDensity.
        Assert.Equal(new Size(40.0, 40.0) + visualDensity.BaseSizeAdjustment, tester.GetSize(FindRadio()));

        // Selected radio.
        tester.PumpWidget(BuildRadio(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints
                .Circle(color: selectedBackgroundColor)
                .Circle(color: selectedFillColor)
                .Circle(color: selectedFillColor, radius: innerRadius));

        // Radio with hover.
        tester.PumpWidget(BuildRadio());
        TestGesture gesture = PointGestureToRadio(tester);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetRadioMaterial(tester), PaintPattern.Paints.Circle(color: hoverColor));
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));

        // Radio with focus.
        tester.PumpWidget(BuildRadio(autofocus: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints.Circle(color: focusColor, radius: splashRadius));
    }

    [Fact(DisplayName = "Radio side property is taken over the theme values")]
    public void RadioSidePropertyIsTakenOverTheThemeValues()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var themeDefaultSide = new BorderSide(color: new Color(0xfffffff0), width: 2.0);
        var themeSelectedSide = new BorderSide(color: new Color(0xfffffff1), width: 3.0);

        var defaultSide = new BorderSide(color: new Color(0xeffffff2), width: 4.0);
        var selectedSide = new BorderSide(color: new Color(0xeffffff3), width: 5.0);

        Widget BuildRadio(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: new ThemeData(
                radioTheme: new RadioThemeData(
                    Side: WidgetStateBorderSide.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return themeSelectedSide;
                        }

                        return themeDefaultSide;
                    }))),
            home: new Scaffold(
                body: new Radio<int>(
                    onChanged: value => { },
                    value: selected ? 0 : 1,
                    groupValue: 0,
                    autofocus: autofocus,
                    side: WidgetStateBorderSide.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedSide;
                        }

                        return defaultSide;
                    }))));

        // Radio.
        tester.PumpWidget(BuildRadio());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: defaultSide.Color, strokeWidth: defaultSide.Width));

        // Selected radio.
        tester.PumpWidget(BuildRadio(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: selectedSide.Color, strokeWidth: selectedSide.Width));
    }

    [Fact(DisplayName = "Radio activeColor property is taken over the theme")]
    public void RadioActiveColorPropertyIsTakenOverTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeDefaultFillColor = new Color(0xfffffff0);
        var themeSelectedFillColor = new Color(0xfffffff1);

        var selectedFillColor = new Color(0xfffffff1);

        Widget BuildRadio(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: new ThemeData(
                radioTheme: new RadioThemeData(
                    FillColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return themeSelectedFillColor;
                        }

                        return themeDefaultFillColor;
                    }))),
            home: new Scaffold(
                body: new Radio<int>(
                    onChanged: value => { },
                    value: selected ? 0 : 1,
                    groupValue: 0,
                    autofocus: autofocus,
                    activeColor: selectedFillColor)));

        // Radio.
        tester.PumpWidget(BuildRadio());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints.Circle(color: MaterialColors.Transparent).Circle(color: themeDefaultFillColor));

        // Selected radio.
        tester.PumpWidget(BuildRadio(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints.Circle(color: MaterialColors.Transparent).Circle(color: selectedFillColor));
    }

    [Fact(DisplayName = "Radio theme overlay color resolves in active/pressed states")]
    public void RadioThemeOverlayColorResolvesInActivePressedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var activePressedOverlayColor = new Color(0xFF000001);
        var inactivePressedOverlayColor = new Color(0xFF000002);

        Color? GetOverlayColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activePressedOverlayColor;
                }

                return inactivePressedOverlayColor;
            }

            return null;
        }

        const double splashRadius = 24.0;

        Widget BuildRadio(bool active) => new MaterialApp(
            theme: new ThemeData(
                radioTheme: new RadioThemeData(
                    OverlayColor: WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor),
                    SplashRadius: splashRadius)),
            home: new Scaffold(body: new Radio<int>(value: active ? 1 : 0, groupValue: 1, onChanged: _ => { })));

        tester.PumpWidget(BuildRadio(active: false));
        tester.Press(FindRadio());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints.Circle(color: inactivePressedOverlayColor, radius: splashRadius));

        tester.PumpWidget(BuildRadio(active: true));
        tester.Press(FindRadio());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints.Circle(color: activePressedOverlayColor, radius: splashRadius));
    }

    [Fact(DisplayName = "Local RadioTheme can override global RadioTheme")]
    public void LocalRadioThemeCanOverrideGlobalRadioTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var globalThemeFillColor = new Color(0xfffffff1);
        var localThemeFillColor = new Color(0xffff0000);

        Widget BuildRadio(bool active) => new MaterialApp(
            theme: new ThemeData(
                radioTheme: new RadioThemeData(
                    FillColor: new WidgetStatePropertyAll<Color?>(globalThemeFillColor))),
            home: new Scaffold(
                body: new RadioTheme(
                    data: new RadioThemeData(FillColor: new WidgetStatePropertyAll<Color?>(localThemeFillColor)),
                    child: new Radio<int>(value: active ? 1 : 0, groupValue: 1, onChanged: _ => { }))));

        tester.PumpWidget(BuildRadio(active: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetRadioMaterial(tester),
            PaintPattern.Paints.Circle(color: MaterialColors.Transparent).Circle(color: localThemeFillColor));
    }
}
