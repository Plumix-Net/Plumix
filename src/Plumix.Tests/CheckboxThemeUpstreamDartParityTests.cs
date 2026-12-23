using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/checkbox_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class CheckboxThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static TestGesture PointGestureToCheckbox(FrameworkDartTester tester)
    {
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        return gesture;
    }

    private static RenderObject GetCheckboxMaterial(FrameworkDartTester tester) =>
        (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>()));

    [Fact(DisplayName = "CheckboxThemeData copyWith, ==, hashCode basics")]
    public void CheckboxThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new CheckboxThemeData().CopyWith(), new CheckboxThemeData());
        Assert.Equal(new CheckboxThemeData().CopyWith().GetHashCode(), new CheckboxThemeData().GetHashCode());
        Assert.Equal(
            new CheckboxThemeData(MarkInsets: EdgeInsets.All(2.0)),
            new CheckboxThemeData().CopyWith(markInsets: EdgeInsets.All(2.0)));
        Assert.NotEqual(
            new CheckboxThemeData(MarkInsets: EdgeInsets.All(3.0)),
            new CheckboxThemeData(MarkInsets: EdgeInsets.All(2.0)));
    }

    [Fact(DisplayName = "CheckboxThemeData lerp special cases")]
    public void CheckboxThemeDataLerpSpecialCases()
    {
        Assert.Equal(new CheckboxThemeData(), CheckboxThemeData.Lerp(null, null, 0));
        var data = new CheckboxThemeData();
        Assert.Same(data, CheckboxThemeData.Lerp(data, data, 0.5));
    }

    [Fact(DisplayName = "CheckboxThemeData defaults")]
    public void CheckboxThemeDataDefaults()
    {
        var themeData = new CheckboxThemeData();
        Assert.Null(themeData.MouseCursor);
        Assert.Null(themeData.FillColor);
        Assert.Null(themeData.CheckColor);
        Assert.Null(themeData.OverlayColor);
        Assert.Null(themeData.SplashRadius);
        Assert.Null(themeData.MaterialTapTargetSize);
        Assert.Null(themeData.VisualDensity);

        var theme = new CheckboxTheme(data: new CheckboxThemeData(), child: new SizedBox());
        Assert.Null(theme.Data.MouseCursor);
        Assert.Null(theme.Data.FillColor);
        Assert.Null(theme.Data.CheckColor);
        Assert.Null(theme.Data.OverlayColor);
        Assert.Null(theme.Data.SplashRadius);
        Assert.Null(theme.Data.MaterialTapTargetSize);
        Assert.Null(theme.Data.VisualDensity);
    }

    [DebugOnlyFact(DisplayName = "Default CheckboxThemeData debugFillProperties")]
    public void DefaultCheckboxThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new CheckboxThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "CheckboxThemeData implements debugFillProperties")]
    public void CheckboxThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new CheckboxThemeData(
            MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(SystemMouseCursors.Click),
            FillColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff0)),
            CheckColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff1)),
            OverlayColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff2)),
            SplashRadius: 1.0,
            MaterialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            VisualDensity: VisualDensity.Standard,
            MarkInsets: EdgeInsets.All(2.0)).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            [
                "mouseCursor: WidgetStatePropertyAll(SystemMouseCursor(click))",
                $"fillColor: WidgetStatePropertyAll({new Color(0xfffffff0)})",
                $"checkColor: WidgetStatePropertyAll({new Color(0xfffffff1)})",
                $"overlayColor: WidgetStatePropertyAll({new Color(0xfffffff2)})",
                "splashRadius: 1.0",
                "materialTapTargetSize: MaterialTapTargetSize.shrinkWrap",
                "visualDensity: VisualDensity#00000(h: 0.0, v: 0.0)",
                "markInsets: EdgeInsets.all(2.0)",
            ],
            description.Select(FrameworkDartTester.IgnoringHashCodes).ToList());
    }

    [DebugOnlyFact(DisplayName = "Checkbox is themeable")]
    public void CheckboxIsThemeable()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        MouseCursor mouseCursor = SystemMouseCursors.Text;
        var defaultFillColor = new Color(0xfffffff0);
        var selectedFillColor = new Color(0xfffffff1);
        var defaultCheckColor = new Color(0xfffffff2);
        var focusedCheckColor = new Color(0xfffffff3);
        var focusOverlayColor = new Color(0xfffffff4);
        var hoverOverlayColor = new Color(0xfffffff5);
        const double splashRadius = 1.0;
        MaterialTapTargetSize materialTapTargetSize = MaterialTapTargetSize.ShrinkWrap;
        var visualDensity = new VisualDensity(vertical: 1.0, horizontal: 1.0);

        Widget BuildCheckbox(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: new ThemeData(
                checkboxTheme: new CheckboxThemeData(
                    MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(mouseCursor),
                    FillColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedFillColor;
                        }

                        return defaultFillColor;
                    }),
                    CheckColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Focused))
                        {
                            return focusedCheckColor;
                        }

                        return defaultCheckColor;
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
                    VisualDensity: visualDensity)),
            home: new Scaffold(body: new Checkbox(onChanged: value => { }, value: selected, autofocus: autofocus)));

        // Checkbox.
        tester.PumpWidget(BuildCheckbox());
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxMaterial(tester), PaintPattern.Paints.RRect(color: defaultFillColor));
        // Size from MaterialTapTargetSize.shrinkWrap with added VisualDensity.
        Assert.Equal(
            new Size(40.0, 40.0) + visualDensity.BaseSizeAdjustment,
            tester.GetSize(Find.ByType<Checkbox>()));

        // Selected checkbox.
        tester.PumpWidget(BuildCheckbox(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxMaterial(tester), PaintPattern.Paints.RRect(color: selectedFillColor));
        PaintAssert.Paints(
            GetCheckboxMaterial(tester),
            PaintPattern.Paints.RRect(color: selectedFillColor).Path(color: defaultCheckColor));

        // Checkbox with hover.
        tester.PumpWidget(BuildCheckbox());
        TestGesture gesture = PointGestureToCheckbox(tester);
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));
        PaintAssert.Paints(GetCheckboxMaterial(tester), PaintPattern.Paints.Circle(color: hoverOverlayColor));

        // Checkbox with focus.
        tester.PumpWidget(BuildCheckbox(autofocus: true, selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetCheckboxMaterial(tester),
            PaintPattern.Paints.Circle(color: focusOverlayColor, radius: splashRadius));
        PaintAssert.Paints(
            GetCheckboxMaterial(tester),
            PaintPattern.Paints.RRect(color: selectedFillColor).Path(color: focusedCheckColor));
    }

    [DebugOnlyFact(DisplayName = "Checkbox properties are taken over the theme values")]
    public void CheckboxPropertiesAreTakenOverTheThemeValues()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        MouseCursor themeMouseCursor = SystemMouseCursors.Click;
        var themeDefaultFillColor = new Color(0xfffffff0);
        var themeSelectedFillColor = new Color(0xfffffff1);
        var themeCheckColor = new Color(0xfffffff2);
        var themeFocusOverlayColor = new Color(0xfffffff3);
        var themeHoverOverlayColor = new Color(0xfffffff4);
        const double themeSplashRadius = 1.0;
        MaterialTapTargetSize themeMaterialTapTargetSize = MaterialTapTargetSize.Padded;
        VisualDensity themeVisualDensity = VisualDensity.Standard;

        MouseCursor mouseCursor = SystemMouseCursors.Text;
        var defaultFillColor = new Color(0xfffffff5);
        var selectedFillColor = new Color(0xfffffff6);
        var checkColor = new Color(0xfffffff7);
        var focusColor = new Color(0xfffffff8);
        var hoverColor = new Color(0xfffffff9);
        const double splashRadius = 2.0;
        MaterialTapTargetSize materialTapTargetSize = MaterialTapTargetSize.ShrinkWrap;
        VisualDensity visualDensity = VisualDensity.Standard;

        Widget BuildCheckbox(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: new ThemeData(
                checkboxTheme: new CheckboxThemeData(
                    MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(themeMouseCursor),
                    FillColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return themeSelectedFillColor;
                        }

                        return themeDefaultFillColor;
                    }),
                    CheckColor: new WidgetStatePropertyAll<Color?>(themeCheckColor),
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
                    VisualDensity: themeVisualDensity)),
            home: new Scaffold(
                body: new Checkbox(
                    onChanged: value => { },
                    value: selected,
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
                    checkColor: checkColor,
                    focusColor: focusColor,
                    hoverColor: hoverColor,
                    splashRadius: splashRadius,
                    materialTapTargetSize: materialTapTargetSize,
                    visualDensity: visualDensity)));

        // Checkbox.
        tester.PumpWidget(BuildCheckbox());
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxMaterial(tester), PaintPattern.Paints.RRect(color: defaultFillColor));
        // Size from MaterialTapTargetSize.shrinkWrap with added VisualDensity.
        Assert.Equal(
            new Size(40.0, 40.0) + visualDensity.BaseSizeAdjustment,
            tester.GetSize(Find.ByType<Checkbox>()));

        // Selected checkbox.
        tester.PumpWidget(BuildCheckbox(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxMaterial(tester), PaintPattern.Paints.RRect(color: selectedFillColor));
        PaintAssert.Paints(
            GetCheckboxMaterial(tester),
            PaintPattern.Paints.RRect(color: selectedFillColor).Path(color: checkColor));

        // Checkbox with hover.
        tester.PumpWidget(BuildCheckbox());
        TestGesture gesture = PointGestureToCheckbox(tester);
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));
        PaintAssert.Paints(GetCheckboxMaterial(tester), PaintPattern.Paints.Circle(color: hoverColor));

        // Checkbox with focus.
        tester.PumpWidget(BuildCheckbox(autofocus: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetCheckboxMaterial(tester),
            PaintPattern.Paints.Circle(color: focusColor, radius: splashRadius));
    }

    [Fact(DisplayName = "Checkbox activeColor property is taken over the theme")]
    public void CheckboxActiveColorPropertyIsTakenOverTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeSelectedFillColor = new Color(0xfffffff1);
        var themeDefaultFillColor = new Color(0xfffffff0);
        var selectedFillColor = new Color(0xfffffff6);

        Widget BuildCheckbox(bool selected = false) => new MaterialApp(
            theme: new ThemeData(
                checkboxTheme: new CheckboxThemeData(
                    FillColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return themeSelectedFillColor;
                        }

                        return themeDefaultFillColor;
                    }))),
            home: new Scaffold(
                body: new Checkbox(onChanged: value => { }, value: selected, activeColor: selectedFillColor)));

        // Unselected checkbox.
        tester.PumpWidget(BuildCheckbox());
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxMaterial(tester), PaintPattern.Paints.RRect(color: themeDefaultFillColor));

        // Selected checkbox.
        tester.PumpWidget(BuildCheckbox(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxMaterial(tester), PaintPattern.Paints.RRect(color: selectedFillColor));
    }

    [Fact(DisplayName = "Checkbox theme overlay color resolves in active/pressed states")]
    public void CheckboxThemeOverlayColorResolvesInActivePressedStates()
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

        Widget BuildCheckbox(bool active) => new MaterialApp(
            theme: new ThemeData(
                checkboxTheme: new CheckboxThemeData(
                    OverlayColor: WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor),
                    SplashRadius: splashRadius)),
            home: new Scaffold(body: new Checkbox(value: active, onChanged: _ => { })));

        tester.PumpWidget(BuildCheckbox(active: false));
        TestGesture gesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            GetCheckboxMaterial(tester),
            PaintPattern.Paints.Circle(color: inactivePressedOverlayColor, radius: splashRadius));

        tester.PumpWidget(BuildCheckbox(active: true));
        TestGesture gesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            GetCheckboxMaterial(tester),
            PaintPattern.Paints.Circle(color: activePressedOverlayColor, radius: splashRadius));

        // Finish gesture to release resources.
        gesture1.Up();
        gesture2.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Local CheckboxTheme can override global CheckboxTheme")]
    public void LocalCheckboxThemeCanOverrideGlobalCheckboxTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var globalThemeFillColor = new Color(0xfffffff1);
        var globalThemeCheckColor = new Color(0xff000000);
        var localThemeFillColor = new Color(0xffff0000);
        var localThemeCheckColor = new Color(0xffffffff);

        Widget BuildCheckbox(bool active) => new MaterialApp(
            theme: new ThemeData(
                checkboxTheme: new CheckboxThemeData(
                    CheckColor: new WidgetStatePropertyAll<Color?>(globalThemeCheckColor),
                    FillColor: new WidgetStatePropertyAll<Color?>(globalThemeFillColor))),
            home: new Scaffold(
                body: new CheckboxTheme(
                    data: new CheckboxThemeData(
                        FillColor: new WidgetStatePropertyAll<Color?>(localThemeFillColor),
                        CheckColor: new WidgetStatePropertyAll<Color?>(localThemeCheckColor)),
                    child: new Checkbox(value: active, onChanged: _ => { }))));

        tester.PumpWidget(BuildCheckbox(active: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxMaterial(tester), PaintPattern.Paints.RRect(color: localThemeFillColor));
        PaintAssert.Paints(
            GetCheckboxMaterial(tester),
            PaintPattern.Paints.RRect(color: localThemeFillColor).Path(color: localThemeCheckColor));
    }

    private static BorderSide ResolvedSide(CheckboxThemeData theme) =>
        theme.Side!.Resolve(new HashSet<WidgetState>())!.Value;

    [Fact(DisplayName = "CheckboxThemeData lerp with null parameters")]
    public void CheckboxThemeDataLerpWithNullParameters()
    {
        CheckboxThemeData lerped = CheckboxThemeData.Lerp(null, null, 0.25);

        Assert.Null(lerped.MouseCursor);
        Assert.Null(lerped.FillColor);
        Assert.Null(lerped.CheckColor);
        Assert.Null(lerped.OverlayColor);
        Assert.Null(lerped.SplashRadius);
        Assert.Null(lerped.MaterialTapTargetSize);
        Assert.Null(lerped.VisualDensity);
        Assert.Null(lerped.Shape);
        Assert.Null(lerped.Side);
        Assert.Null(lerped.MarkInsets);
    }

    [Fact(DisplayName = "CheckboxThemeData lerp from populated to null parameters")]
    public void CheckboxThemeDataLerpFromPopulatedToNullParameters()
    {
        var theme = new CheckboxThemeData(
            FillColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff0)),
            CheckColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff1)),
            OverlayColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff2)),
            SplashRadius: 3.0,
            MaterialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            VisualDensity: new VisualDensity(vertical: 1.0, horizontal: 1.0),
            Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            Side: new BorderSide(new Color(0xff000000), 4.0),
            MarkInsets: EdgeInsets.All(4.0));
        CheckboxThemeData lerped = CheckboxThemeData.Lerp(theme, null, 0.5);

        AssertSameColor(new Color(0x80fffff0), lerped.FillColor!.Resolve(new HashSet<WidgetState>()));
        AssertSameColor(new Color(0x80fffff1), lerped.CheckColor!.Resolve(new HashSet<WidgetState>()));
        AssertSameColor(new Color(0x80fffff2), lerped.OverlayColor!.Resolve(new HashSet<WidgetState>()));
        Assert.Equal(1.5, lerped.SplashRadius);
        Assert.Null(lerped.MaterialTapTargetSize);
        Assert.Null(lerped.VisualDensity);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(2.0))),
            lerped.Shape);
        Assert.Equal(2.0, ResolvedSide(lerped).Width);
        AssertSameColor(new Color(0x80000000), ResolvedSide(lerped).Color);
        Assert.Equal(EdgeInsets.All(2.0), lerped.MarkInsets);
    }

    [Fact(DisplayName = "CheckboxThemeData lerp from null to populated parameters")]
    public void CheckboxThemeDataLerpFromNullToPopulatedParameters()
    {
        var theme = new CheckboxThemeData(
            FillColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff0)),
            CheckColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff1)),
            OverlayColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff2)),
            SplashRadius: 4.0,
            MaterialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            VisualDensity: new VisualDensity(vertical: 1.0, horizontal: 1.0),
            Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            Side: new BorderSide(new Color(0xff000000), 4.0),
            MarkInsets: EdgeInsets.All(4.0));
        CheckboxThemeData lerped = CheckboxThemeData.Lerp(null, theme, 0.25);

        AssertSameColor(new Color(0x40fffff0), lerped.FillColor!.Resolve(new HashSet<WidgetState>()));
        AssertSameColor(new Color(0x40fffff1), lerped.CheckColor!.Resolve(new HashSet<WidgetState>()));
        AssertSameColor(new Color(0x40fffff2), lerped.OverlayColor!.Resolve(new HashSet<WidgetState>()));
        Assert.Equal(1, lerped.SplashRadius);
        Assert.Null(lerped.MaterialTapTargetSize);
        Assert.Null(lerped.VisualDensity);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(1.0))),
            lerped.Shape);
        Assert.Equal(1.0, ResolvedSide(lerped).Width);
        AssertSameColor(new Color(0x40000000), ResolvedSide(lerped).Color);
        Assert.Equal(EdgeInsets.All(1.0), lerped.MarkInsets);
    }

    [Fact(DisplayName = "CheckboxThemeData lerp from populated parameters")]
    public void CheckboxThemeDataLerpFromPopulatedParameters()
    {
        var themeA = new CheckboxThemeData(
            FillColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff0)),
            CheckColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff1)),
            OverlayColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff2)),
            SplashRadius: 3.0,
            MaterialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            VisualDensity: new VisualDensity(vertical: 1.0, horizontal: 1.0),
            Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            Side: new BorderSide(new Color(0xff000000), 4.0),
            MarkInsets: EdgeInsets.All(4.0));
        var themeB = new CheckboxThemeData(
            FillColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff3)),
            CheckColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff4)),
            OverlayColor: WidgetStateProperty<Color?>.All(new Color(0xfffffff5)),
            SplashRadius: 9.0,
            MaterialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            VisualDensity: new VisualDensity(vertical: 2.0, horizontal: 2.0),
            Shape: new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(1.0))),
            Side: new BorderSide(new Color(0xff000000), 3.0),
            MarkInsets: EdgeInsets.All(2.0));
        CheckboxThemeData lerped = CheckboxThemeData.Lerp(themeA, themeB, 0.5);

        AssertSameColor(new Color(0xfffffff1), lerped.FillColor!.Resolve(new HashSet<WidgetState>()));
        AssertSameColor(new Color(0xfffffff2), lerped.CheckColor!.Resolve(new HashSet<WidgetState>()));
        AssertSameColor(new Color(0xfffffff3), lerped.OverlayColor!.Resolve(new HashSet<WidgetState>()));
        Assert.Equal(6, lerped.SplashRadius);
        Assert.Equal(MaterialTapTargetSize.ShrinkWrap, lerped.MaterialTapTargetSize);
        Assert.Equal(new VisualDensity(vertical: 2.0, horizontal: 2.0), lerped.VisualDensity);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(2.5))),
            lerped.Shape);
        Assert.Equal(new BorderSide(new Color(0xff000000), 3.5), ResolvedSide(lerped));
        Assert.Equal(EdgeInsets.All(3.0), lerped.MarkInsets);
    }

    [Fact(DisplayName = "WidgetStateBorderSide properly lerp in CheckboxThemeData.side")]
    public void WidgetStateBorderSideProperlyLerpInCheckboxThemeDataSide()
    {
        using FrameworkDartTester tester = CreateTester();
        ColorScheme colorScheme = null!;

        Widget BuildCheckbox(Color seedColor)
        {
            colorScheme = ColorScheme.FromSeed(seedColor: seedColor);
            return new MaterialApp(
                theme: new ThemeData(
                    colorScheme: colorScheme,
                    checkboxTheme: new CheckboxThemeData(
                        Side: WidgetStateBorderSide.ResolveWith(
                            states => new BorderSide(color: colorScheme.Primary, width: 4.0)))),
                home: new Scaffold(body: new Checkbox(value: false, onChanged: _ => { })));
        }

        tester.PumpWidget(BuildCheckbox(seedColor: MaterialColors.Red));
        tester.PumpAndSettle();

        RenderBox GetCheckboxRenderBox() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        PaintAssert.Paints(GetCheckboxRenderBox(), PaintPattern.Paints.DRRect(color: colorScheme.Primary));

        tester.PumpWidget(BuildCheckbox(seedColor: MaterialColors.Blue));
        tester.Pump(GestureConstants.PressTimeout);

        PaintAssert.Paints(GetCheckboxRenderBox(), PaintPattern.Paints.DRRect(color: colorScheme.Primary));
    }
}
