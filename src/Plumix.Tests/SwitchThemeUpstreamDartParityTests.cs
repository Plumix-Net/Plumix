using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/switch_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SwitchThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static TestGesture PointGestureToSwitch(FrameworkDartTester tester)
    {
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
        return gesture;
    }

    private static RenderObject GetSwitchMaterial(FrameworkDartTester tester) =>
        (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>()));

    [Fact(DisplayName = "SwitchThemeData copyWith, ==, hashCode basics")]
    public void SwitchThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new SwitchThemeData().CopyWith(), new SwitchThemeData());
        Assert.Equal(new SwitchThemeData().CopyWith().GetHashCode(), new SwitchThemeData().GetHashCode());
    }

    [Fact(DisplayName = "SwitchThemeData lerp special cases")]
    public void SwitchThemeDataLerpSpecialCases()
    {
        var data = new SwitchThemeData();
        Assert.Same(data, SwitchThemeData.Lerp(data, data, 0.5));
    }

    [Fact(DisplayName = "SwitchThemeData defaults")]
    public void SwitchThemeDataDefaults()
    {
        var themeData = new SwitchThemeData();
        Assert.Null(themeData.ThumbColor);
        Assert.Null(themeData.TrackColor);
        Assert.Null(themeData.TrackOutlineColor);
        Assert.Null(themeData.TrackOutlineWidth);
        Assert.Null(themeData.MouseCursor);
        Assert.Null(themeData.MaterialTapTargetSize);
        Assert.Null(themeData.OverlayColor);
        Assert.Null(themeData.SplashRadius);
        Assert.Null(themeData.ThumbIcon);
        Assert.Null(themeData.Padding);

        var theme = new SwitchTheme(data: new SwitchThemeData(), child: new SizedBox());
        Assert.Null(theme.Data.ThumbColor);
        Assert.Null(theme.Data.TrackColor);
        Assert.Null(theme.Data.TrackOutlineColor);
        Assert.Null(theme.Data.TrackOutlineWidth);
        Assert.Null(theme.Data.MouseCursor);
        Assert.Null(theme.Data.MaterialTapTargetSize);
        Assert.Null(theme.Data.OverlayColor);
        Assert.Null(theme.Data.SplashRadius);
        Assert.Null(theme.Data.ThumbIcon);
        Assert.Null(theme.Data.Padding);
    }

    [DebugOnlyFact(DisplayName = "Default SwitchThemeData debugFillProperties")]
    public void DefaultSwitchThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new SwitchThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "SwitchThemeData implements debugFillProperties")]
    public void SwitchThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new SwitchThemeData(
            ThumbColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff0)),
            TrackColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff1)),
            TrackOutlineColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff3)),
            TrackOutlineWidth: new WidgetStatePropertyAll<double?>(6.0),
            MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(SystemMouseCursors.Click),
            MaterialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            OverlayColor: new WidgetStatePropertyAll<Color?>(new Color(0xfffffff2)),
            SplashRadius: 1.0,
            ThumbIcon: new WidgetStatePropertyAll<Icon?>(new Icon(new IconData(123))),
            Padding: EdgeInsets.All(4.0)).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal($"thumbColor: WidgetStatePropertyAll({new Color(0xfffffff0)})", description[0]);
        Assert.Equal($"trackColor: WidgetStatePropertyAll({new Color(0xfffffff1)})", description[1]);
        Assert.Equal($"trackOutlineColor: WidgetStatePropertyAll({new Color(0xfffffff3)})", description[2]);
        Assert.Equal("trackOutlineWidth: WidgetStatePropertyAll(6.0)", description[3]);
        Assert.Equal("materialTapTargetSize: MaterialTapTargetSize.shrinkWrap", description[4]);
        Assert.Equal("mouseCursor: WidgetStatePropertyAll(SystemMouseCursor(click))", description[5]);
        Assert.Equal($"overlayColor: WidgetStatePropertyAll({new Color(0xfffffff2)})", description[6]);
        Assert.Equal("splashRadius: 1.0", description[7]);
        Assert.Equal("thumbIcon: WidgetStatePropertyAll(Icon(IconData(U+0007B)))", description[8]);
        Assert.Equal("padding: EdgeInsets.all(4.0)", description[9]);
    }

    [DebugOnlyFact(DisplayName = "Material2 - Switch is themeable")]
    public void Material2SwitchIsThemeable()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var defaultThumbColor = new Color(0xfffffff0);
        var selectedThumbColor = new Color(0xfffffff1);
        var defaultTrackColor = new Color(0xfffffff2);
        var selectedTrackColor = new Color(0xfffffff3);
        var defaultTrackOutlineColor = new Color(0xfffffff4);
        var selectedTrackOutlineColor = new Color(0xfffffff5);
        const double defaultTrackOutlineWidth = 3.0;
        const double selectedTrackOutlineWidth = 6.0;
        MouseCursor mouseCursor = SystemMouseCursors.Text;
        MaterialTapTargetSize materialTapTargetSize = MaterialTapTargetSize.ShrinkWrap;
        var focusOverlayColor = new Color(0xfffffff4);
        var hoverOverlayColor = new Color(0xfffffff5);
        const double splashRadius = 1.0;
        var icon1 = new Icon(Icons.Check);
        var icon2 = new Icon(Icons.Close);

        var themeData = new ThemeData(
            useMaterial3: false,
            switchTheme: new SwitchThemeData(
                ThumbColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return selectedThumbColor;
                    }

                    return defaultThumbColor;
                }),
                TrackColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return selectedTrackColor;
                    }

                    return defaultTrackColor;
                }),
                TrackOutlineColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return selectedTrackOutlineColor;
                    }

                    return defaultTrackOutlineColor;
                }),
                TrackOutlineWidth: WidgetStateProperty<double?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return selectedTrackOutlineWidth;
                    }

                    return defaultTrackOutlineWidth;
                }),
                MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(mouseCursor),
                MaterialTapTargetSize: materialTapTargetSize,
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
                ThumbIcon: WidgetStateProperty<Icon?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return icon1;
                    }

                    return icon2;
                })));
        Widget BuildSwitch(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new Switch(
                    dragStartBehavior: DragStartBehavior.Down,
                    value: selected,
                    onChanged: value => { },
                    autofocus: autofocus)));

        // Switch.
        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: defaultTrackColor)
                .RRect(color: defaultTrackOutlineColor, strokeWidth: defaultTrackOutlineWidth)
                .RRect()
                .RRect()
                .RRect()
                .RRect(color: defaultThumbColor));
        // Size from MaterialTapTargetSize.shrinkWrap.
        Assert.Equal(new Size(59.0, 40.0), tester.GetSize(Find.ByType<Switch>()));

        // Selected switch.
        tester.PumpWidget(BuildSwitch(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: selectedTrackColor)
                .RRect(color: selectedTrackOutlineColor, strokeWidth: selectedTrackOutlineWidth)
                .RRect()
                .RRect()
                .RRect()
                .RRect(color: selectedThumbColor));

        // Switch with hover.
        tester.PumpWidget(BuildSwitch());
        TestGesture gesture = PointGestureToSwitch(tester);
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));
        PaintAssert.Paints(GetSwitchMaterial(tester), PaintPattern.Paints.Circle(color: hoverOverlayColor));

        // Switch with focus.
        tester.PumpWidget(BuildSwitch(autofocus: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints.Circle(color: focusOverlayColor, radius: splashRadius));
    }

    [DebugOnlyFact(DisplayName = "Material3 - Switch is themeable")]
    public void Material3SwitchIsThemeable()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var defaultThumbColor = new Color(0xfffffff0);
        var selectedThumbColor = new Color(0xfffffff1);
        var defaultTrackColor = new Color(0xfffffff2);
        var selectedTrackColor = new Color(0xfffffff3);
        var defaultTrackOutlineColor = new Color(0xfffffff4);
        var selectedTrackOutlineColor = new Color(0xfffffff5);
        const double defaultTrackOutlineWidth = 3.0;
        const double selectedTrackOutlineWidth = 6.0;
        MouseCursor mouseCursor = SystemMouseCursors.Text;
        MaterialTapTargetSize materialTapTargetSize = MaterialTapTargetSize.ShrinkWrap;
        var focusOverlayColor = new Color(0xfffffff4);
        var hoverOverlayColor = new Color(0xfffffff5);
        const double splashRadius = 1.0;
        var icon1 = new Icon(Icons.Check);
        var icon2 = new Icon(Icons.Close);

        var themeData = new ThemeData(
            switchTheme: new SwitchThemeData(
                ThumbColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return selectedThumbColor;
                    }

                    return defaultThumbColor;
                }),
                TrackColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return selectedTrackColor;
                    }

                    return defaultTrackColor;
                }),
                TrackOutlineColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return selectedTrackOutlineColor;
                    }

                    return defaultTrackOutlineColor;
                }),
                TrackOutlineWidth: WidgetStateProperty<double?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return selectedTrackOutlineWidth;
                    }

                    return defaultTrackOutlineWidth;
                }),
                MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(mouseCursor),
                MaterialTapTargetSize: materialTapTargetSize,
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
                ThumbIcon: WidgetStateProperty<Icon?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return icon1;
                    }

                    return icon2;
                })));
        Widget BuildSwitch(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new Switch(
                    dragStartBehavior: DragStartBehavior.Down,
                    value: selected,
                    onChanged: value => { },
                    autofocus: autofocus)));

        // Switch.
        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: defaultTrackColor)
                .RRect(color: defaultTrackOutlineColor, strokeWidth: defaultTrackOutlineWidth)
                .RRect(color: defaultThumbColor)
                .Paragraph());
        // Size from MaterialTapTargetSize.shrinkWrap.
        Assert.Equal(new Size(60.0, 40.0), tester.GetSize(Find.ByType<Switch>()));

        // Selected switch.
        tester.PumpWidget(BuildSwitch(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: selectedTrackColor)
                .RRect(color: selectedTrackOutlineColor, strokeWidth: selectedTrackOutlineWidth)
                .RRect(color: selectedThumbColor)
                .Paragraph());

        // Switch with hover.
        tester.PumpWidget(BuildSwitch());
        TestGesture gesture = PointGestureToSwitch(tester);
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));
        PaintAssert.Paints(GetSwitchMaterial(tester), PaintPattern.Paints.Circle(color: hoverOverlayColor));

        // Switch with focus.
        tester.PumpWidget(BuildSwitch(autofocus: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints.Circle(color: focusOverlayColor, radius: splashRadius));
    }

    [DebugOnlyFact(DisplayName = "Material2 - Switch properties are taken over the theme values")]
    public void Material2SwitchPropertiesAreTakenOverTheThemeValues()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var themeDefaultThumbColor = new Color(0xfffffff0);
        var themeSelectedThumbColor = new Color(0xfffffff1);
        var themeDefaultTrackColor = new Color(0xfffffff2);
        var themeSelectedTrackColor = new Color(0xfffffff3);
        var themeDefaultOutlineColor = new Color(0xfffffff6);
        var themeSelectedOutlineColor = new Color(0xfffffff7);
        const double themeDefaultOutlineWidth = 5.0;
        const double themeSelectedOutlineWidth = 7.0;
        MouseCursor themeMouseCursor = SystemMouseCursors.Click;
        MaterialTapTargetSize themeMaterialTapTargetSize = MaterialTapTargetSize.Padded;
        var themeFocusOverlayColor = new Color(0xfffffff4);
        var themeHoverOverlayColor = new Color(0xfffffff5);
        const double themeSplashRadius = 1.0;

        var defaultThumbColor = new Color(0xffffff0f);
        var selectedThumbColor = new Color(0xffffff1f);
        var defaultTrackColor = new Color(0xffffff2f);
        var selectedTrackColor = new Color(0xffffff3f);
        var defaultOutlineColor = new Color(0xffffff6f);
        var selectedOutlineColor = new Color(0xffffff7f);
        const double defaultOutlineWidth = 6.0;
        const double selectedOutlineWidth = 8.0;
        MouseCursor mouseCursor = SystemMouseCursors.Text;
        MaterialTapTargetSize materialTapTargetSize = MaterialTapTargetSize.ShrinkWrap;
        var focusColor = new Color(0xffffff4f);
        var hoverColor = new Color(0xffffff5f);
        const double splashRadius = 2.0;

        var themeData = new ThemeData(
            useMaterial3: false,
            switchTheme: new SwitchThemeData(
                ThumbColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedThumbColor;
                    }

                    return themeDefaultThumbColor;
                }),
                TrackColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedTrackColor;
                    }

                    return themeDefaultTrackColor;
                }),
                TrackOutlineColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedOutlineColor;
                    }

                    return themeDefaultOutlineColor;
                }),
                TrackOutlineWidth: WidgetStateProperty<double?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedOutlineWidth;
                    }

                    return themeDefaultOutlineWidth;
                }),
                MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(themeMouseCursor),
                MaterialTapTargetSize: themeMaterialTapTargetSize,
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
                ThumbIcon: WidgetStateProperty<Icon?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return null;
                    }

                    return null;
                })));

        Widget BuildSwitch(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new Switch(
                    value: selected,
                    onChanged: value => { },
                    autofocus: autofocus,
                    thumbColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedThumbColor;
                        }

                        return defaultThumbColor;
                    }),
                    trackColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedTrackColor;
                        }

                        return defaultTrackColor;
                    }),
                    trackOutlineColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedOutlineColor;
                        }

                        return defaultOutlineColor;
                    }),
                    trackOutlineWidth: WidgetStateProperty<double?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedOutlineWidth;
                        }

                        return defaultOutlineWidth;
                    }),
                    mouseCursor: mouseCursor,
                    materialTapTargetSize: materialTapTargetSize,
                    focusColor: focusColor,
                    hoverColor: hoverColor,
                    splashRadius: splashRadius,
                    thumbIcon: WidgetStateProperty<Icon?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return new Icon(Icons.Add);
                        }

                        return new Icon(Icons.AccessAlarm);
                    }))));

        // Switch.
        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: defaultTrackColor)
                .RRect(color: defaultOutlineColor, strokeWidth: defaultOutlineWidth)
                .RRect()
                .RRect()
                .RRect()
                .RRect(color: defaultThumbColor));
        // Size from MaterialTapTargetSize.shrinkWrap.
        Assert.Equal(new Size(59.0, 40.0), tester.GetSize(Find.ByType<Switch>()));

        // Selected switch.
        tester.PumpWidget(BuildSwitch(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: selectedTrackColor)
                .RRect(color: selectedOutlineColor, strokeWidth: selectedOutlineWidth)
                .RRect()
                .RRect()
                .RRect()
                .RRect(color: selectedThumbColor));

        // Switch with hover.
        tester.PumpWidget(BuildSwitch());
        TestGesture gesture = PointGestureToSwitch(tester);
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));
        PaintAssert.Paints(GetSwitchMaterial(tester), PaintPattern.Paints.Circle(color: hoverColor));

        // Switch with focus.
        tester.PumpWidget(BuildSwitch(autofocus: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints.Circle(color: focusColor, radius: splashRadius));
    }

    [DebugOnlyFact(DisplayName = "Material3 - Switch properties are taken over the theme values")]
    public void Material3SwitchPropertiesAreTakenOverTheThemeValues()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var themeDefaultThumbColor = new Color(0xfffffff0);
        var themeSelectedThumbColor = new Color(0xfffffff1);
        var themeDefaultTrackColor = new Color(0xfffffff2);
        var themeSelectedTrackColor = new Color(0xfffffff3);
        var themeDefaultOutlineColor = new Color(0xfffffff6);
        var themeSelectedOutlineColor = new Color(0xfffffff7);
        const double themeDefaultOutlineWidth = 5.0;
        const double themeSelectedOutlineWidth = 7.0;
        MouseCursor themeMouseCursor = SystemMouseCursors.Click;
        MaterialTapTargetSize themeMaterialTapTargetSize = MaterialTapTargetSize.Padded;
        var themeFocusOverlayColor = new Color(0xfffffff4);
        var themeHoverOverlayColor = new Color(0xfffffff5);
        const double themeSplashRadius = 1.0;

        var defaultThumbColor = new Color(0xffffff0f);
        var selectedThumbColor = new Color(0xffffff1f);
        var defaultTrackColor = new Color(0xffffff2f);
        var selectedTrackColor = new Color(0xffffff3f);
        var defaultOutlineColor = new Color(0xffffff6f);
        var selectedOutlineColor = new Color(0xffffff7f);
        const double defaultOutlineWidth = 6.0;
        const double selectedOutlineWidth = 8.0;
        MouseCursor mouseCursor = SystemMouseCursors.Text;
        MaterialTapTargetSize materialTapTargetSize = MaterialTapTargetSize.ShrinkWrap;
        var focusColor = new Color(0xffffff4f);
        var hoverColor = new Color(0xffffff5f);
        const double splashRadius = 2.0;

        var themeData = new ThemeData(
            switchTheme: new SwitchThemeData(
                ThumbColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedThumbColor;
                    }

                    return themeDefaultThumbColor;
                }),
                TrackColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedTrackColor;
                    }

                    return themeDefaultTrackColor;
                }),
                TrackOutlineColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedOutlineColor;
                    }

                    return themeDefaultOutlineColor;
                }),
                TrackOutlineWidth: WidgetStateProperty<double?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedOutlineWidth;
                    }

                    return themeDefaultOutlineWidth;
                }),
                MouseCursor: new WidgetStatePropertyAll<MouseCursor?>(themeMouseCursor),
                MaterialTapTargetSize: themeMaterialTapTargetSize,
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
                ThumbIcon: WidgetStateProperty<Icon?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return null;
                    }

                    return null;
                })));

        Widget BuildSwitch(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new Switch(
                    value: selected,
                    onChanged: value => { },
                    autofocus: autofocus,
                    thumbColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedThumbColor;
                        }

                        return defaultThumbColor;
                    }),
                    trackColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedTrackColor;
                        }

                        return defaultTrackColor;
                    }),
                    trackOutlineColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedOutlineColor;
                        }

                        return defaultOutlineColor;
                    }),
                    trackOutlineWidth: WidgetStateProperty<double?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return selectedOutlineWidth;
                        }

                        return defaultOutlineWidth;
                    }),
                    mouseCursor: mouseCursor,
                    materialTapTargetSize: materialTapTargetSize,
                    focusColor: focusColor,
                    hoverColor: hoverColor,
                    splashRadius: splashRadius,
                    thumbIcon: WidgetStateProperty<Icon?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return new Icon(Icons.Add);
                        }

                        return new Icon(Icons.AccessAlarm);
                    }))));

        // Switch.
        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: defaultTrackColor)
                .RRect(color: defaultOutlineColor, strokeWidth: defaultOutlineWidth)
                .RRect(color: defaultThumbColor)
                .Paragraph(offset: new Offset(12, 12)));
        // Size from MaterialTapTargetSize.shrinkWrap.
        Assert.Equal(new Size(60.0, 40.0), tester.GetSize(Find.ByType<Switch>()));

        // Selected switch.
        tester.PumpWidget(BuildSwitch(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: selectedTrackColor)
                .RRect(color: selectedOutlineColor, strokeWidth: selectedOutlineWidth)
                .RRect(color: selectedThumbColor));

        // Switch with hover.
        tester.PumpWidget(BuildSwitch());
        TestGesture gesture = PointGestureToSwitch(tester);
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));
        PaintAssert.Paints(GetSwitchMaterial(tester), PaintPattern.Paints.Circle(color: hoverColor));

        // Switch with focus.
        tester.PumpWidget(BuildSwitch(autofocus: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints.Circle(color: focusColor, radius: splashRadius));
    }

    [Fact(DisplayName = "Material2 - Switch active and inactive properties are taken over the theme values")]
    public void Material2SwitchActiveAndInactivePropertiesAreTakenOverTheThemeValues()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var themeDefaultThumbColor = new Color(0xfffffff0);
        var themeSelectedThumbColor = new Color(0xfffffff1);
        var themeDefaultTrackColor = new Color(0xfffffff2);
        var themeSelectedTrackColor = new Color(0xfffffff3);

        var defaultThumbColor = new Color(0xffffff0f);
        var selectedThumbColor = new Color(0xffffff1f);
        var defaultTrackColor = new Color(0xffffff2f);
        var selectedTrackColor = new Color(0xffffff3f);

        var themeData = new ThemeData(
            useMaterial3: false,
            switchTheme: new SwitchThemeData(
                ThumbColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedThumbColor;
                    }

                    return themeDefaultThumbColor;
                }),
                TrackColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedTrackColor;
                    }

                    return themeDefaultTrackColor;
                })));

        Widget BuildSwitch(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new Switch(
                    value: selected,
                    onChanged: value => { },
                    autofocus: autofocus,
                    activeColor: selectedThumbColor,
                    inactiveThumbColor: defaultThumbColor,
                    activeTrackColor: selectedTrackColor,
                    inactiveTrackColor: defaultTrackColor)));

        // Unselected switch.
        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: defaultTrackColor)
                .RRect()
                .RRect()
                .RRect()
                .RRect()
                .RRect(color: defaultThumbColor));

        // Selected switch.
        tester.PumpWidget(BuildSwitch(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: selectedTrackColor)
                .RRect()
                .RRect()
                .RRect()
                .RRect()
                .RRect(color: selectedThumbColor));
    }

    [Fact(DisplayName = "Material3 - Switch active and inactive properties are taken over the theme values")]
    public void Material3SwitchActiveAndInactivePropertiesAreTakenOverTheThemeValues()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var themeDefaultThumbColor = new Color(0xfffffff0);
        var themeSelectedThumbColor = new Color(0xfffffff1);
        var themeDefaultTrackColor = new Color(0xfffffff2);
        var themeSelectedTrackColor = new Color(0xfffffff3);

        var defaultThumbColor = new Color(0xffffff0f);
        var selectedThumbColor = new Color(0xffffff1f);
        var defaultTrackColor = new Color(0xffffff2f);
        var selectedTrackColor = new Color(0xffffff3f);

        var themeData = new ThemeData(
            switchTheme: new SwitchThemeData(
                ThumbColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedThumbColor;
                    }

                    return themeDefaultThumbColor;
                }),
                TrackColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return themeSelectedTrackColor;
                    }

                    return themeDefaultTrackColor;
                })));

        Widget BuildSwitch(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new Switch(
                    value: selected,
                    onChanged: value => { },
                    autofocus: autofocus,
                    activeColor: selectedThumbColor,
                    inactiveThumbColor: defaultThumbColor,
                    activeTrackColor: selectedTrackColor,
                    inactiveTrackColor: defaultTrackColor)));

        // Unselected switch.
        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: defaultTrackColor)
                .RRect(color: themeData.ColorScheme.Outline)
                .RRect(color: defaultThumbColor));

        // Selected switch.
        tester.PumpWidget(BuildSwitch(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints.RRect(color: selectedTrackColor).RRect().RRect(color: selectedThumbColor));
    }

    [Fact(DisplayName = "Material2 - Switch theme overlay color resolves in active/pressed states")]
    public void Material2SwitchThemeOverlayColorResolvesInActivePressedStates()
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
        var themeData = new ThemeData(
            useMaterial3: false,
            switchTheme: new SwitchThemeData(
                OverlayColor: WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor),
                SplashRadius: splashRadius));

        Widget BuildSwitch(bool active) => new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new Switch(value: active, onChanged: _ => { })));

        tester.PumpWidget(BuildSwitch(active: false));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints.RRect().Circle(color: inactivePressedOverlayColor, radius: splashRadius));

        tester.PumpWidget(BuildSwitch(active: true));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints.RRect().Circle(color: activePressedOverlayColor, radius: splashRadius));
    }

    [Fact(DisplayName = "Material3 - Switch theme overlay color resolves in active/pressed states")]
    public void Material3SwitchThemeOverlayColorResolvesInActivePressedStates()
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
        var themeData = new ThemeData(
            switchTheme: new SwitchThemeData(
                OverlayColor: WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor),
                SplashRadius: splashRadius));

        Widget BuildSwitch(bool active) => new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new Switch(value: active, onChanged: _ => { })));

        tester.PumpWidget(BuildSwitch(active: false));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints.RRect().RRect().Circle(color: inactivePressedOverlayColor, radius: splashRadius));

        tester.PumpWidget(BuildSwitch(active: true));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints.RRect().Circle(color: activePressedOverlayColor, radius: splashRadius));
    }

    [Fact(DisplayName = "Material2 - Local SwitchTheme can override global SwitchTheme")]
    public void Material2LocalSwitchThemeCanOverrideGlobalSwitchTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var globalThemeThumbColor = new Color(0xfffffff1);
        var globalThemeTrackColor = new Color(0xfffffff2);
        var globalThemeOutlineColor = new Color(0xfffffff3);
        const double globalThemeOutlineWidth = 6.0;
        var localThemeThumbColor = new Color(0xffff0000);
        var localThemeTrackColor = new Color(0xffff0000);
        var localThemeOutlineColor = new Color(0xffff0000);
        const double localThemeOutlineWidth = 4.0;

        var themeData = new ThemeData(
            useMaterial3: false,
            switchTheme: new SwitchThemeData(
                ThumbColor: new WidgetStatePropertyAll<Color?>(globalThemeThumbColor),
                TrackColor: new WidgetStatePropertyAll<Color?>(globalThemeTrackColor),
                TrackOutlineColor: new WidgetStatePropertyAll<Color?>(globalThemeOutlineColor),
                TrackOutlineWidth: new WidgetStatePropertyAll<double?>(globalThemeOutlineWidth)));
        Widget BuildSwitch(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new SwitchTheme(
                    data: new SwitchThemeData(
                        ThumbColor: new WidgetStatePropertyAll<Color?>(localThemeThumbColor),
                        TrackColor: new WidgetStatePropertyAll<Color?>(localThemeTrackColor),
                        TrackOutlineColor: new WidgetStatePropertyAll<Color?>(localThemeOutlineColor),
                        TrackOutlineWidth: new WidgetStatePropertyAll<double?>(localThemeOutlineWidth)),
                    child: new Switch(value: selected, onChanged: value => { }, autofocus: autofocus))));

        tester.PumpWidget(BuildSwitch(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: localThemeTrackColor)
                .RRect(color: localThemeOutlineColor, strokeWidth: localThemeOutlineWidth)
                .RRect()
                .RRect()
                .RRect()
                .RRect(color: localThemeThumbColor));
    }

    [Fact(DisplayName = "Material3 - Local SwitchTheme can override global SwitchTheme")]
    public void Material3LocalSwitchThemeCanOverrideGlobalSwitchTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var globalThemeThumbColor = new Color(0xfffffff1);
        var globalThemeTrackColor = new Color(0xfffffff2);
        var globalThemeOutlineColor = new Color(0xfffffff3);
        const double globalThemeOutlineWidth = 6.0;
        var localThemeThumbColor = new Color(0xffff0000);
        var localThemeTrackColor = new Color(0xffff0000);
        var localThemeOutlineColor = new Color(0xffff0000);
        const double localThemeOutlineWidth = 4.0;

        var themeData = new ThemeData(
            switchTheme: new SwitchThemeData(
                ThumbColor: new WidgetStatePropertyAll<Color?>(globalThemeThumbColor),
                TrackColor: new WidgetStatePropertyAll<Color?>(globalThemeTrackColor),
                TrackOutlineColor: new WidgetStatePropertyAll<Color?>(globalThemeOutlineColor),
                TrackOutlineWidth: new WidgetStatePropertyAll<double?>(globalThemeOutlineWidth)));
        Widget BuildSwitch(bool selected = false, bool autofocus = false) => new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new SwitchTheme(
                    data: new SwitchThemeData(
                        ThumbColor: new WidgetStatePropertyAll<Color?>(localThemeThumbColor),
                        TrackColor: new WidgetStatePropertyAll<Color?>(localThemeTrackColor),
                        TrackOutlineColor: new WidgetStatePropertyAll<Color?>(localThemeOutlineColor),
                        TrackOutlineWidth: new WidgetStatePropertyAll<double?>(localThemeOutlineWidth)),
                    child: new Switch(value: selected, onChanged: value => { }, autofocus: autofocus))));

        tester.PumpWidget(BuildSwitch(selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints
                .RRect(color: localThemeTrackColor)
                .RRect(color: localThemeOutlineColor, strokeWidth: localThemeOutlineWidth)
                .RRect(color: localThemeThumbColor));
    }

    [Fact(DisplayName = "SwitchTheme padding is respected")]
    public void SwitchThemePaddingIsRespected()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSwitch(EdgeInsets? padding = null) => new MaterialApp(
            theme: new ThemeData(switchTheme: new SwitchThemeData(Padding: padding)),
            home: new Scaffold(body: new Center(child: new Switch(value: true, onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitch());

        Assert.Equal(new Size(60.0, 48.0), tester.GetSize(Find.ByType<Switch>()));

        tester.PumpWidget(BuildSwitch(padding: EdgeInsets.Zero));
        tester.PumpAndSettle();

        Assert.Equal(new Size(52.0, 48.0), tester.GetSize(Find.ByType<Switch>()));

        tester.PumpWidget(BuildSwitch(padding: EdgeInsets.All(4.0)));
        tester.PumpAndSettle();

        Assert.Equal(new Size(60.0, 56.0), tester.GetSize(Find.ByType<Switch>()));
    }
}
