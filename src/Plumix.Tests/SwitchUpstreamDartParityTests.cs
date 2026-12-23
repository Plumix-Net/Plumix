using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Plumix.Cupertino;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/switch_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SwitchUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Widget BuildAdaptiveSwitch(
        TargetPlatform platform,
        bool enabled = true,
        bool value = true,
        bool autofocus = false,
        FocusNode? focusNode = null,
        Color? focusColor = null,
        SwitchThemeData? overallSwitchThemeData = null,
        SwitchThemeData? switchThemeData = null,
        Adaptation<SwitchThemeData>? switchThemeAdaptation = null)
    {
        Widget adaptiveSwitch = Switch.Adaptive(
            focusNode: focusNode,
            autofocus: autofocus,
            focusColor: focusColor,
            value: value,
            onChanged: enabled ? _ => { } : null);

        return new MaterialApp(
            theme: new ThemeData(
                platform: platform,
                switchTheme: overallSwitchThemeData,
                adaptations: switchThemeAdaptation == null ? null : [switchThemeAdaptation]),
            home: new StatefulBuilder(
                builder: (context, setState) => new Material.Material(
                    child: new Center(
                        child: switchThemeData == null
                            ? adaptiveSwitch
                            : new SwitchTheme(data: switchThemeData, child: adaptiveSwitch)))));
    }

    private static readonly ThemeData ThemeValue = new ThemeData();

    [Fact(DisplayName = "Switch can toggle on tap")]
    public void SwitchCanToggleOnTap()
    {
        using FrameworkDartTester tester = CreateTester();
        Key switchKey = new UniqueKey();
        bool value = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(
                builder: (context, setState) => new MaterialApp(
                    theme: ThemeValue,
                    home: new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                key: switchKey,
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));

        Assert.False(value);
        tester.Tap(Find.ByKey(switchKey));
        Assert.True(value);
    }

    [Fact(DisplayName = "Switch size is configurable by ThemeData.materialTapTargetSize")]
    public void SwitchSizeIsConfigurableByThemeDataMaterialTapTargetSize()
    {
        using FrameworkDartTester tester = CreateTester();
        bool material3 = ThemeValue.UseMaterial3;
        tester.PumpWidget(new Theme(
            data: ThemeValue with { MaterialTapTargetSize = MaterialTapTargetSize.Padded },
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(
                    child: new Center(
                        child: new Switch(
                            dragStartBehavior: DragStartBehavior.Down,
                            value: true,
                            onChanged: newValue => { }))))));

        // switch width = trackWidth - 2 * trackRadius + _kSwitchMinSize
        // M2 width = 33 - 2 * 7 + 40
        // M3 width = 52 - 2 * 16 + 40
        Assert.Equal(
            material3 ? new Size(60.0, 48.0) : new Size(59.0, 48.0),
            tester.GetSize(Find.ByType<Switch>()));

        tester.PumpWidget(new Theme(
            data: ThemeValue with { MaterialTapTargetSize = MaterialTapTargetSize.ShrinkWrap },
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(
                    child: new Center(
                        child: new Switch(
                            dragStartBehavior: DragStartBehavior.Down,
                            value: true,
                            onChanged: newValue => { }))))));

        Assert.Equal(
            material3 ? new Size(60.0, 40.0) : new Size(59.0, 40.0),
            tester.GetSize(Find.ByType<Switch>()));
    }

    [Fact(DisplayName = "Switch can drag (LTR)")]
    public void SwitchCanDragLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        bool value = false;

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));

        Assert.False(value);

        tester.Drag(Find.ByType<Switch>(), new Offset(-30.0, 0.0));

        Assert.False(value);

        tester.Drag(Find.ByType<Switch>(), new Offset(30.0, 0.0));

        Assert.True(value);

        tester.Pump();
        tester.Drag(Find.ByType<Switch>(), new Offset(30.0, 0.0));

        Assert.True(value);

        tester.Pump();
        tester.Drag(Find.ByType<Switch>(), new Offset(-30.0, 0.0));

        Assert.False(value);
    }

    [Fact(DisplayName = "Switch can drag with dragStartBehavior")]
    public void SwitchCanDragWithDragStartBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        bool value = false;

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));

        Assert.False(value);
        tester.Drag(Find.ByType<Switch>(), new Offset(-30.0, 0.0));
        Assert.False(value);

        tester.Drag(Find.ByType<Switch>(), new Offset(30.0, 0.0));
        Assert.True(value);
        tester.Pump();
        tester.Drag(Find.ByType<Switch>(), new Offset(30.0, 0.0));
        Assert.True(value);
        tester.Pump();
        tester.Drag(Find.ByType<Switch>(), new Offset(-30.0, 0.0));
        Assert.False(value);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(
                builder: (context, setState) => new Material.Material(
                    child: new Center(
                        child: new Switch(
                            value: value,
                            onChanged: newValue => setState(() => value = newValue)))))));
        tester.PumpAndSettle();
        Rect switchRect = tester.GetRect(Find.ByType<Switch>());

        TestGesture gesture = tester.StartGesture(switchRect.Center, PointerDeviceKind.Touch);
        // We have to execute the drag in two frames because the first update will
        // just set the start position.
        gesture.MoveBy(new Offset(20.0, 0.0));
        gesture.MoveBy(new Offset(20.0, 0.0));
        Assert.False(value);
        gesture.Up();
        Assert.True(value);
        tester.Pump();

        gesture = tester.StartGesture(switchRect.Center, PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(20.0, 0.0));
        gesture.MoveBy(new Offset(20.0, 0.0));
        Assert.True(value);
        gesture.Up();
        Assert.True(value);
        tester.Pump();

        gesture = tester.StartGesture(switchRect.Center, PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(-20.0, 0.0));
        gesture.MoveBy(new Offset(-20.0, 0.0));
        Assert.True(value);
        gesture.Up();
        Assert.False(value);
    }

    [Fact(DisplayName = "Switch can drag (RTL)")]
    public void SwitchCanDragRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        bool value = false;

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));

        tester.Drag(Find.ByType<Switch>(), new Offset(30.0, 0.0));

        Assert.False(value);

        tester.Drag(Find.ByType<Switch>(), new Offset(-30.0, 0.0));

        Assert.True(value);

        tester.Pump();
        tester.Drag(Find.ByType<Switch>(), new Offset(-30.0, 0.0));

        Assert.True(value);

        tester.Pump();
        tester.Drag(Find.ByType<Switch>(), new Offset(30.0, 0.0));

        Assert.False(value);
    }

    [Fact(DisplayName = "Material2 - Switch has default colors when enabled")]
    public void Material2SwitchHasDefaultColorsWhenEnabled()
    {
        using FrameworkDartTester tester = CreateTester();
        bool value = false;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    // Black with 32% opacity
                    color: new Color(0x52000000),
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: MaterialColors.Grey.Shade50));
        tester.Drag(Find.ByType<Switch>(), new Offset(-30.0, 0.0));
        tester.Pump();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: new Color(0x802196f3),
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: new Color(0xff2196f3)));
    }

    [Fact(DisplayName = "Material3 - Switch has default colors when enabled")]
    public void Material3SwitchHasDefaultColorsWhenEnabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        ColorScheme colors = theme.ColorScheme;
        bool value = false;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .Save()
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.SurfaceContainerHighest,
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect(
                    style: PaintingStyle.Stroke,
                    color: colors.Outline,
                    rrect: RRect.FromLTRBR(5.0, 9.0, 55.0, 39.0, Radius.Circular(16.0)))
                .RRect(color: colors.Outline));
        tester.Drag(Find.ByType<Switch>(), new Offset(-30.0, 0.0));
        tester.Pump();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .Save()
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.Primary,
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect()
                .RRect(color: colors.OnPrimary));
    }

    [Fact(DisplayName = "Switch.adaptive(Cupertino) has default colors when enabled")]
    public void SwitchAdaptiveCupertinoHasDefaultColorsWhenEnabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        ColorScheme colors = theme.ColorScheme;
        bool value = false;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: Switch.Adaptive(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .Save()
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.SurfaceContainerHighest,
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect(
                    style: PaintingStyle.Stroke,
                    color: colors.Outline,
                    rrect: RRect.FromLTRBR(5.0, 9.0, 55.0, 39.0, Radius.Circular(16.0)))
                .RRect(color: colors.Outline));
        tester.Drag(Find.ByType<Switch>(), new Offset(-30.0, 0.0));
        tester.Pump();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .Save()
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.Primary,
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect()
                .RRect(color: colors.OnPrimary));
    }

    [Fact(DisplayName = "Material2 - Switch has default colors when disabled")]
    public void Material2SwitchHasDefaultColorsWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(
                    child: new Center(child: new Switch(value: false, onChanged: null))))));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: MaterialColors.Black12,
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: MaterialColors.Grey.Shade400));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(child: new Center(child: new Switch(value: true, onChanged: null))))));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: MaterialColors.Black12,
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: MaterialColors.Grey.Shade400));
    }

    [Fact(DisplayName = "Material3 - Inactive Switch has default colors when disabled")]
    public void Material3InactiveSwitchHasDefaultColorsWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        ColorScheme colors = themeData.ColorScheme;

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(
                    child: new Center(child: new Switch(value: false, onChanged: null))))));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .Save()
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.SurfaceContainerHighest.WithOpacity(0.12),
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect(
                    style: PaintingStyle.Stroke,
                    color: colors.OnSurface.WithOpacity(0.12),
                    rrect: RRect.FromLTRBR(5.0, 9.0, 55.0, 39.0, Radius.Circular(16.0)))
                .RRect(color: Color.AlphaBlend(colors.OnSurface.WithOpacity(0.38), colors.Surface)));
    }

    [Fact(DisplayName = "Material3 - Active Switch has default colors when disabled")]
    public void Material3ActiveSwitchHasDefaultColorsWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        ColorScheme colors = themeData.ColorScheme;
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(child: new Center(child: new Switch(value: true, onChanged: null))))));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .Save()
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.OnSurface.WithOpacity(0.12),
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect()
                .RRect(color: colors.Surface));
    }

    [Fact(DisplayName = "Material2 - Switch default overlayColor resolves hovered/focused state")]
    public void Material2SwitchDefaultOverlayColorResolvesHoveredFocusedState()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Switch");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        Finder FindSwitch() => Find.ByWidgetPredicate(widget => widget is Switch);

        RenderObject GetSwitchMaterial(FrameworkDartTester tester) =>
            (RenderObject)Material.Material.Of(tester.Element(FindSwitch()));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Switch(focusNode: focusNode, value: true, onChanged: _ => { }))));

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();

        PaintAssert.Paints(GetSwitchMaterial(tester), PaintPattern.Paints.Circle(color: ThemeValue.FocusColor));

        // On both hovered and focused, the overlay color should show hovered overlay color.
        Offset center = tester.GetCenter(Find.ByType<Switch>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();

        PaintAssert.Paints(GetSwitchMaterial(tester), PaintPattern.Paints.Circle(color: ThemeValue.HoverColor));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material3 - Switch default overlayColor resolves hovered/focused state")]
    public void Material3SwitchDefaultOverlayColorResolvesHoveredFocusedState()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        var focusNode = new FocusNode(debugLabel: "Switch");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        Finder FindSwitch() => Find.ByWidgetPredicate(widget => widget is Switch);

        RenderObject GetSwitchMaterial(FrameworkDartTester tester) =>
            (RenderObject)Material.Material.Of(tester.Element(FindSwitch()));

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Switch(focusNode: focusNode, value: true, onChanged: _ => { }))));

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();

        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints.Circle(color: theme.ColorScheme.Primary.WithOpacity(0.1)));

        // On both hovered and focused, the overlay color should show hovered overlay color.
        Offset center = tester.GetCenter(Find.ByType<Switch>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            GetSwitchMaterial(tester),
            PaintPattern.Paints.Circle(color: theme.ColorScheme.Primary.WithOpacity(0.08)));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material2 - Switch can be set color")]
    public void Material2SwitchCanBeSetColor()
    {
        using FrameworkDartTester tester = CreateTester();
        bool value = false;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: value,
                                onChanged: newValue => setState(() => value = newValue),
                                activeColor: MaterialColors.Red[500],
                                activeTrackColor: MaterialColors.Green[500],
                                inactiveThumbColor: MaterialColors.Yellow[500],
                                inactiveTrackColor: MaterialColors.Blue[500])))))));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: MaterialColors.Blue[500],
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: MaterialColors.Yellow[500]));
        tester.Drag(Find.ByType<Switch>(), new Offset(-30.0, 0.0));
        tester.Pump();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: MaterialColors.Green[500],
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: MaterialColors.Red[500]));
    }

    [Fact(DisplayName = "Material3 - Switch can be set color")]
    public void Material3SwitchCanBeSetColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        ColorScheme colors = themeData.ColorScheme;

        bool value = false;
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: value,
                                onChanged: newValue => setState(() => value = newValue),
                                activeColor: MaterialColors.Red[500],
                                activeTrackColor: MaterialColors.Green[500],
                                inactiveThumbColor: MaterialColors.Yellow[500],
                                inactiveTrackColor: MaterialColors.Blue[500])))))));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: MaterialColors.Blue[500],
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect(style: PaintingStyle.Stroke, color: colors.Outline)
                .RRect(color: MaterialColors.Yellow[500]));
        tester.Drag(Find.ByType<Switch>(), new Offset(-30.0, 0.0));
        tester.Pump();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: MaterialColors.Green[500],
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect()
                .RRect(color: MaterialColors.Red[500]));
    }

    [Fact(DisplayName = "Drag ends after animation completes")]
    public void DragEndsAfterAnimationCompletes()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/17773
        bool value = false;
        tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));

        Assert.False(value);

        Rect switchRect = tester.GetRect(Find.ByType<Switch>());
        TestGesture gesture = tester.StartGesture(switchRect.CenterLeft, PointerDeviceKind.Touch);
        tester.Pump();
        gesture.MoveBy(new Offset(switchRect.Width, 0.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200));

        Assert.True(value);
        Assert.False(tester.HasRunningAnimations);
    }

    [Fact(DisplayName = "can veto switch dragging result")]
    public void CanVetoSwitchDraggingResult()
    {
        using FrameworkDartTester tester = CreateTester();
        bool value = false;

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: value,
                                onChanged: newValue => setState(() => value = value || newValue))))))));

        // Move a little to the right, not past the middle.
        TestGesture gesture = tester.StartGesture(
            tester.GetRect(Find.ByType<Switch>()).Center,
            PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(ScrollPhysics.KTouchSlop + 0.1, 0.0));
        tester.Pump();
        gesture.MoveBy(new Offset(-ScrollPhysics.KTouchSlop + 5.1, 0.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.False(value);
        ToggleableState state = tester.State<ToggleableState>(Find.Descendant(
            of: Find.ByType<Switch>(),
            matching: Find.ByWidgetPredicate(widget => widget is MaterialSwitch)));
        Assert.True(state.Position.Value < 0.5);
        tester.Pump();
        tester.PumpAndSettle();
        Assert.False(value);
        Assert.Equal(0, state.Position.Value);

        // Move past the middle.
        gesture = tester.StartGesture(tester.GetRect(Find.ByType<Switch>()).Center, PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(ScrollPhysics.KTouchSlop + 0.1, 0.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.True(value);
        Assert.True(state.Position.Value > 0.5);

        tester.Pump();
        tester.PumpAndSettle();
        Assert.True(value);
        Assert.Equal(1.0, state.Position.Value);

        // Now move back to the left, the revert animation should play.
        gesture = tester.StartGesture(tester.GetRect(Find.ByType<Switch>()).Center, PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(-ScrollPhysics.KTouchSlop - 0.1, 0.0));
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.True(value);
        Assert.True(state.Position.Value < 0.5);

        tester.Pump();
        tester.PumpAndSettle();
        Assert.True(value);
        Assert.Equal(1.0, state.Position.Value);
    }

    [DebugOnlyFact(DisplayName = "switch has semantic events")]
    public void SwitchHasSemanticEvents()
    {
        using FrameworkDartTester tester = CreateTester();
        object? semanticEvent = null;
        bool value = false;
        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            message => semanticEvent = message);
        var semanticsTester = new SemanticsTester(tester);

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));
        tester.Tap(Find.ByType<Switch>());
        RenderObject @object = tester.FirstRenderObject<RenderObject>(Find.ByType<Switch>());

        Assert.True(value);
        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["type"] = "tap",
                ["nodeId"] = @object.DebugSemantics!.Id,
                ["data"] = new Dictionary<string, object?>(),
            },
            semanticEvent);
        Assert.True(@object.DebugSemantics!.GetSemanticsData().HasAction(SemanticsActions.Tap));

        semanticsTester.Dispose();
        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            null);
    }

    [DebugOnlyFact(DisplayName = "switch sends semantic events from parent if fully merged")]
    public void SwitchSendsSemanticEventsFromParentIfFullyMerged()
    {
        using FrameworkDartTester tester = CreateTester();
        object? semanticEvent = null;
        bool value = false;
        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            message => semanticEvent = message);
        var semanticsTester = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new StatefulBuilder(builder: (context, setState) =>
            {
                void OnChanged(bool newValue)
                {
                    setState(() => value = newValue);
                }

                return new Material.Material(
                    child: new MergeSemantics(
                        child: new ListTile(
                            leading: new Text("test"),
                            onTap: () => OnChanged(!value),
                            trailing: new Switch(value: value, onChanged: OnChanged))));
            })));
        tester.Tap(Find.ByType<MergeSemantics>());
        RenderObject @object = tester.FirstRenderObject<RenderObject>(Find.ByType<MergeSemantics>());

        Assert.True(value);
        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["type"] = "tap",
                ["nodeId"] = @object.DebugSemantics!.Id,
                ["data"] = new Dictionary<string, object?>(),
            },
            semanticEvent);
        Assert.True(@object.DebugSemantics!.GetSemanticsData().HasAction(SemanticsActions.Tap));

        semanticsTester.Dispose();
        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            null);
    }

    [Fact(DisplayName = "Switch.adaptive")]
    public void SwitchAdaptive()
    {
        using FrameworkDartTester tester = CreateTester();
        bool value = false;
        var activeTrackColor = new Color(0xffff1200);
        var inactiveTrackColor = new Color(0xffff12ff);
        var thumbColor = new Color(0xffffff00);
        var focusColor = new Color(0xff00ff00);

        Widget BuildFrame(TargetPlatform platform) => new MaterialApp(
            theme: new ThemeData(platform: platform),
            home: new StatefulBuilder(
                builder: (context, setState) => new Material.Material(
                    child: new Center(
                        child: Switch.Adaptive(
                            value: value,
                            activeColor: activeTrackColor,
                            inactiveTrackColor: inactiveTrackColor,
                            thumbColor: new WidgetStatePropertyAll<Color?>(thumbColor),
                            focusColor: focusColor,
                            onChanged: newValue => setState(() => value = newValue))))));

        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            value = false;
            tester.PumpWidget(BuildFrame(platform));
            Finds.OneWidget(Find.ByType<Switch>());
            Finds.Nothing(Find.ByType<CupertinoSwitch>());

            Switch adaptiveSwitch = tester.Widget<Switch>(Find.ByType<Switch>());
            Assert.Equal(activeTrackColor, adaptiveSwitch.ActiveColor);
            Assert.Equal(inactiveTrackColor, adaptiveSwitch.InactiveTrackColor);
            Assert.Equal(thumbColor, adaptiveSwitch.ThumbColor?.Resolve(new HashSet<WidgetState>()));
            Assert.Equal(focusColor, adaptiveSwitch.FocusColor);

            Assert.False(value);
            tester.Tap(Find.ByType<Switch>());
            Assert.True(value);
        }

        foreach (TargetPlatform platform in new TargetPlatform[]
        {
            TargetPlatform.Android,
            TargetPlatform.Fuchsia,
            TargetPlatform.Linux,
            TargetPlatform.Windows,
        })
        {
            value = false;
            tester.PumpWidget(BuildFrame(platform));
            tester.PumpAndSettle(); // Finish the theme change animation.
            Finds.Nothing(Find.ByType<CupertinoSwitch>());
            Assert.False(value);
            tester.Tap(Find.ByType<Switch>());
            Assert.True(value);
        }
    }

    [DebugOnlyFact(DisplayName = "Switch.adaptive default mouse cursor(Cupertino)")]
    public void SwitchAdaptiveDefaultMouseCursorCupertino()
    {
        using FrameworkDartTester tester = CreateTester();
        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            tester.PumpWidget(BuildAdaptiveSwitch(platform: platform, value: false));
            Size switchSize = tester.GetSize(Find.ByType<Switch>());
            Assert.Equal(new Size(60.0, 48.0), switchSize);
            TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
            gesture.AddPointer(location: tester.GetCenter(Find.ByType<Switch>()));
            tester.Pump();
            gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
            Assert.Equal(
                false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
                ActiveCursor(gesture));

            tester.PumpWidget(BuildAdaptiveSwitch(platform: platform));
            Assert.Equal(
                false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
                ActiveCursor(gesture));

            // Test disabled switch.
            tester.PumpWidget(BuildAdaptiveSwitch(platform: platform, enabled: false, value: false));
            Assert.Equal(
                SystemMouseCursors.Basic,
                ActiveCursor(gesture));
            gesture.RemovePointer(location: tester.GetCenter(Find.ByType<Switch>()));
            tester.Pump();
        }
    }

    [Fact(DisplayName = "Switch.adaptive default thumb/track color and size(Cupertino)")]
    public void SwitchAdaptiveDefaultThumbTrackColorAndSizeCupertino()
    {
        using FrameworkDartTester tester = CreateTester();
        Color thumbColor = MaterialColors.White;
        var inactiveTrackColor = Color.FromARGB(40, 120, 120, 128); // Default inactive track color.
        var activeTrackColor = Color.FromARGB(255, 52, 199, 89); // Default active track color.
        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            // Switches have same sizes on both platform but they are more compact on macOS.
            var trackRRect = platform == TargetPlatform.IOS
                ? RRect.FromLTRBR(4.5, 8.5, 55.5, 39.5, Radius.Circular(15.5))
                : RRect.FromLTRBR(4.5, 4.5, 55.5, 35.5, Radius.Circular(15.5));
            var inactiveThumbRRect = platform == TargetPlatform.IOS
                ? RRect.FromLTRBR(6.0, 10.0, 34.0, 38.0, Radius.Circular(14.0))
                : RRect.FromLTRBR(6.0, 6.0, 34.0, 34.0, Radius.Circular(14.0));
            var activeThumbRRect = platform == TargetPlatform.IOS
                ? RRect.FromLTRBR(26.0, 10.0, 54.0, 38.0, Radius.Circular(14.0))
                : RRect.FromLTRBR(26.0, 6.0, 54.0, 34.0, Radius.Circular(14.0));
            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(platform: platform, value: false));
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: inactiveTrackColor, rrect: trackRRect)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: thumbColor, rrect: inactiveThumbRRect));
            Finds.OneWidget(Find.ByType<Opacity>());
            Assert.Equal(1.0, tester.Widget<Opacity>(Find.ByType<Opacity>()).Value);

            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(platform: platform));
            tester.Pump();
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: activeTrackColor, rrect: trackRRect)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: thumbColor, rrect: activeThumbRRect));
            Finds.OneWidget(Find.ByType<Opacity>());
            Assert.Equal(1.0, tester.Widget<Opacity>(Find.ByType<Opacity>()).Value);

            // Test disabled switch.
            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(platform: platform, enabled: false, value: false));
            tester.Pump();
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: inactiveTrackColor, rrect: trackRRect)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: thumbColor, rrect: inactiveThumbRRect));
            Finds.OneWidget(Find.ByType<Opacity>());
            Assert.Equal(0.5, tester.Widget<Opacity>(Find.ByType<Opacity>()).Value);

            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(platform: platform, enabled: false));
            tester.Pump();
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: activeTrackColor, rrect: trackRRect)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: thumbColor, rrect: activeThumbRRect));
            Finds.OneWidget(Find.ByType<Opacity>());
            Assert.Equal(0.5, tester.Widget<Opacity>(Find.ByType<Opacity>()).Value);
        }
    }

    [Fact(DisplayName = "Default Switch.adaptive are not affected by ThemeData.switchThemeData on iOS/macOS")]
    public void DefaultSwitchAdaptiveAreNotAffectedByThemeDataSwitchThemeDataOnIOSMacOS()
    {
        using FrameworkDartTester tester = CreateTester();
        Color defaultThumbColor = MaterialColors.White;
        var defaultInactiveTrackColor = Color.FromARGB(40, 120, 120, 128);
        var defaultActiveTrackColor = Color.FromARGB(255, 52, 199, 89);
        Color updatedThumbColor = MaterialColors.Red;
        Color updatedTrackColor = MaterialColors.Green;
        var overallSwitchTheme = new SwitchThemeData(
            ThumbColor: new WidgetStatePropertyAll<Color?>(updatedThumbColor),
            TrackColor: new WidgetStatePropertyAll<Color?>(updatedTrackColor));
        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(platform: platform, overallSwitchThemeData: overallSwitchTheme));
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: defaultActiveTrackColor)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: defaultThumbColor));

            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(
                platform: platform,
                value: false,
                overallSwitchThemeData: overallSwitchTheme));
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: defaultInactiveTrackColor)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: defaultThumbColor));

            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(
                platform: platform,
                enabled: false,
                value: false,
                overallSwitchThemeData: overallSwitchTheme));
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: defaultInactiveTrackColor)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: defaultThumbColor));
        }

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildAdaptiveSwitch(
            platform: TargetPlatform.Android,
            overallSwitchThemeData: overallSwitchTheme));
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(color: new Color(updatedTrackColor.Value))
                .RRect()
                .RRect(color: new Color(updatedThumbColor.Value)));
    }

    [Fact(DisplayName = "Default Switch.adaptive are not affected by SwitchThemeData on iOS/macOS")]
    public void DefaultSwitchAdaptiveAreNotAffectedBySwitchThemeDataOnIOSMacOS()
    {
        using FrameworkDartTester tester = CreateTester();
        Color defaultThumbColor = MaterialColors.White;
        var defaultInactiveTrackColor = Color.FromARGB(40, 120, 120, 128);
        var defaultActiveTrackColor = Color.FromARGB(255, 52, 199, 89);
        Color updatedThumbColor = MaterialColors.Red;
        Color updatedTrackColor = MaterialColors.Green;
        var switchTheme = new SwitchThemeData(
            ThumbColor: new WidgetStatePropertyAll<Color?>(updatedThumbColor),
            TrackColor: new WidgetStatePropertyAll<Color?>(updatedTrackColor));
        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(platform: platform, switchThemeData: switchTheme));
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: defaultActiveTrackColor)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: defaultThumbColor));

            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(platform: platform, value: false, switchThemeData: switchTheme));
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: defaultInactiveTrackColor)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: defaultThumbColor));

            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(
                platform: platform,
                enabled: false,
                value: false,
                switchThemeData: switchTheme));
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: defaultInactiveTrackColor)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: defaultThumbColor));
        }

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildAdaptiveSwitch(platform: TargetPlatform.Android, switchThemeData: switchTheme));
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(color: new Color(updatedTrackColor.Value))
                .RRect()
                .RRect(color: new Color(updatedThumbColor.Value)));
    }

    [Fact(DisplayName = "Override default adaptive SwitchThemeData on iOS/macOS")]
    public void OverrideDefaultAdaptiveSwitchThemeDataOnIOSMacOS()
    {
        using FrameworkDartTester tester = CreateTester();
        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(
                platform: platform,
                switchThemeData: new SwitchThemeData(
                    ThumbColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Yellow),
                    TrackColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Brown)),
                switchThemeAdaptation: new SwitchThemeAdaptation()));

            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: new Color(MaterialColors.DeepPurple.Value))
                    .RRect()
                    .RRect()
                    .RRect()
                    .RRect()
                    .RRect(color: new Color(MaterialColors.LightGreen.Value)));
        }

        // Other platforms should not be affected by the adaptive switch theme.
        foreach (TargetPlatform platform in new TargetPlatform[]
        {
            TargetPlatform.Android,
            TargetPlatform.Fuchsia,
            TargetPlatform.Linux,
            TargetPlatform.Windows,
        })
        {
            tester.PumpWidget(new Container());
            tester.PumpWidget(BuildAdaptiveSwitch(
                platform: platform,
                switchThemeData: new SwitchThemeData(
                    ThumbColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Yellow),
                    TrackColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Brown)),
                switchThemeAdaptation: new SwitchThemeAdaptation()));

            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: new Color(MaterialColors.Brown.Value))
                    .RRect()
                    .RRect(color: new Color(MaterialColors.Yellow.Value)));
        }
    }

    [Fact(DisplayName = "Switch.adaptive default focus color(Cupertino)")]
    public void SwitchAdaptiveDefaultFocusColorCupertino()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var node = new FocusNode();
        AddTearDown(() => node.Dispose());
        tester.PumpWidget(BuildAdaptiveSwitch(platform: TargetPlatform.MacOS, autofocus: true, focusNode: node));
        tester.PumpAndSettle();
        Assert.True(node.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(color: new Color(0xff34c759))
                .RRect()
                .RRect(color: new Color(0xcc6ef28f), strokeWidth: 3.5, style: PaintingStyle.Stroke)
                .RRect()
                .RRect()
                .RRect()
                .RRect(color: new Color(0xffffffff)));

        tester.PumpWidget(BuildAdaptiveSwitch(
            platform: TargetPlatform.MacOS,
            autofocus: true,
            focusNode: node,
            focusColor: MaterialColors.Red));
        tester.PumpAndSettle();
        Assert.True(node.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(color: new Color(0xff34c759))
                .RRect()
                .RRect(color: new Color(MaterialColors.Red.Value), strokeWidth: 3.5, style: PaintingStyle.Stroke)
                .RRect()
                .RRect()
                .RRect()
                .RRect(color: new Color(0xffffffff)));
    }

    [Fact(DisplayName = "Material2 - Switch is focusable and has correct focus color")]
    public void Material2SwitchIsFocusableAndHasCorrectFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Switch");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool value = true;
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Switch(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                            focusColor: MaterialColors.Orange[500],
                            autofocus: true,
                            focusNode: focusNode)))));

        tester.PumpWidget(BuildApp());

        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: new Color(0x802196f3),
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .Circle(color: MaterialColors.Orange[500])
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: new Color(0xff2196f3)));

        // Check the false value.
        value = false;
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: new Color(0x52000000),
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .Circle(color: MaterialColors.Orange[500])
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: new Color(0xfffafafa)));

        // Check what happens when disabled.
        value = false;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        Assert.False(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: new Color(0x1f000000),
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: new Color(0xffbdbdbd)));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material3 - Switch is focusable and has correct focus color")]
    public void Material3SwitchIsFocusableAndHasCorrectFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        ColorScheme colors = themeData.ColorScheme;
        var focusNode = new FocusNode(debugLabel: "Switch");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool value = true;
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: themeData,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Switch(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                            focusColor: MaterialColors.Orange[500],
                            autofocus: true,
                            focusNode: focusNode)))));

        tester.PumpWidget(BuildApp());

        // active, enabled switch
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.Primary,
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .Circle(color: MaterialColors.Orange[500]));

        // Check the false value: inactive enabled switch
        value = false;
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.SurfaceContainerHighest,
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect(
                    style: PaintingStyle.Stroke,
                    color: colors.Outline,
                    rrect: RRect.FromLTRBR(5.0, 9.0, 55.0, 39.0, Radius.Circular(16.0)))
                .Circle(color: MaterialColors.Orange[500]));

        // Check what happens when disabled: inactive disabled switch.
        value = false;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        Assert.False(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.SurfaceContainerHighest.WithOpacity(0.12),
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect(
                    style: PaintingStyle.Stroke,
                    color: colors.OnSurface.WithOpacity(0.12),
                    rrect: RRect.FromLTRBR(5.0, 9.0, 55.0, 39.0, Radius.Circular(16.0)))
                .RRect(color: Color.AlphaBlend(colors.OnSurface.WithOpacity(0.38), colors.Surface)));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Switch with splash radius set")]
    public void SwitchWithSplashRadiusSet()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        const double splashRadius = 30;
        Widget BuildApp() => new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(
                    child: new Switch(
                        value: true,
                        onChanged: newValue => { },
                        focusColor: MaterialColors.Orange[500],
                        autofocus: true,
                        splashRadius: splashRadius))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.Circle(color: MaterialColors.Orange[500], radius: splashRadius));
    }

    [Fact(DisplayName = "Material2 - Switch can be hovered and has correct hover color")]
    public void Material2SwitchCanBeHoveredAndHasCorrectHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool value = true;
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Switch(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                            hoverColor: MaterialColors.Orange[500])))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: new Color(0x802196f3),
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: new Color(0xff2196f3)));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: new Color(0x802196f3),
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .Circle(color: MaterialColors.Orange[500])
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: new Color(0xff2196f3)));

        // Check what happens when disabled.
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: new Color(0x1f000000),
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: new Color(0xffbdbdbd)));
    }

    [Fact(DisplayName = "Material3 - Switch can be hovered and has correct hover color")]
    public void Material3SwitchCanBeHoveredAndHasCorrectHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        ColorScheme colors = themeData.ColorScheme;
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool value = true;
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: themeData,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Switch(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                            hoverColor: MaterialColors.Orange[500])))));

        // active enabled switch
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(color: colors.Primary, rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect()
                .RRect(color: colors.OnPrimary));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(color: colors.Primary, rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .Circle(color: MaterialColors.Orange[500]));

        // Check what happens for disabled active switch
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: colors.OnSurface.WithOpacity(0.12),
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect()
                .RRect(color: colors.Surface.WithOpacity(1.0)));
    }

    [Fact(DisplayName = "Switch can be toggled by keyboard shortcuts")]
    public void SwitchCanBeToggledByKeyboardShortcuts()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool value = true;
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Switch(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                            focusColor: MaterialColors.Orange[500],
                            autofocus: true)))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.PumpAndSettle();
        // On web, switches don't respond to the enter key.
        Assert.False(value);
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.PumpAndSettle();
        Assert.True(value);
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        Assert.False(value);
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        Assert.True(value);
    }

    [DebugOnlyFact(DisplayName = "Switch changes mouse cursor when hovered")]
    public void SwitchChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test Switch.adaptive() constructor
        tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new Scaffold(
                body: new Align(
                    alignment: Alignment.TopLeft,
                    child: new Material.Material(
                        child: new MouseRegion(
                            cursor: SystemMouseCursors.Forbidden,
                            child: Switch.Adaptive(
                                mouseCursor: SystemMouseCursors.Text,
                                value: true,
                                onChanged: _ => { })))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<Switch>()));

        tester.Pump();

        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));

        // Test Switch() constructor
        tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new Scaffold(
                body: new Align(
                    alignment: Alignment.TopLeft,
                    child: new Material.Material(
                        child: new MouseRegion(
                            cursor: SystemMouseCursors.Forbidden,
                            child: new Switch(
                                mouseCursor: SystemMouseCursors.Text,
                                value: true,
                                onChanged: _ => { })))))));

        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));

        // Test default cursor
        tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new Scaffold(
                body: new Align(
                    alignment: Alignment.TopLeft,
                    child: new Material.Material(
                        child: new MouseRegion(
                            cursor: SystemMouseCursors.Forbidden,
                            child: new Switch(value: true, onChanged: _ => { })))))));

        Assert.Equal(SystemMouseCursors.Click, ActiveCursor(gesture));

        // Test default cursor when disabled
        tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new Scaffold(
                body: new Align(
                    alignment: Alignment.TopLeft,
                    child: new Material.Material(
                        child: new MouseRegion(
                            cursor: SystemMouseCursors.Forbidden,
                            child: new Switch(value: true, onChanged: null)))))));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Material switch should not recreate its render object when disabled")]
    public void MaterialSwitchShouldNotRecreateItsRenderObjectWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/61247.
        bool value = true;
        bool enabled = true;
        StateSetter stateSetter = null!;
        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new StatefulBuilder(builder: (context, setState) =>
                {
                    stateSetter = setState;
                    return new Material.Material(
                        child: new Center(
                            child: new Switch(
                                value: value,
                                onChanged: !enabled ? null : newValue => setState(() => value = newValue))));
                }))));

        ToggleableState oldSwitchState = tester.State<ToggleableState>(Find.ByWidgetPredicate(
            widget => widget is MaterialSwitch));

        stateSetter(() => value = false);
        tester.Pump();
        // Disable the switch when the implicit animation begins.
        stateSetter(() => enabled = false);
        tester.Pump();

        ToggleableState updatedSwitchState = tester.State<ToggleableState>(Find.ByWidgetPredicate(
            widget => widget is MaterialSwitch));

        Assert.False(updatedSwitchState.IsInteractive);
        Assert.Equal(oldSwitchState, updatedSwitchState);
        Assert.False(updatedSwitchState.Position.IsCompleted);
        Assert.False(updatedSwitchState.Position.IsDismissed);
    }

    [Fact(DisplayName = "Material2 - Switch thumb color resolves in active/enabled states")]
    public void Material2SwitchThumbColorResolvesInActiveEnabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeEnabledThumbColor = new Color(0xFF000001);
        var activeDisabledThumbColor = new Color(0xFF000002);
        var inactiveEnabledThumbColor = new Color(0xFF000003);
        var inactiveDisabledThumbColor = new Color(0xFF000004);

        Color GetThumbColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activeDisabledThumbColor;
                }

                return inactiveDisabledThumbColor;
            }

            if (states.Contains(WidgetState.Selected))
            {
                return activeEnabledThumbColor;
            }

            return inactiveEnabledThumbColor;
        }

        WidgetStateColor thumbColor = WidgetStateColor.ResolveWith(GetThumbColor);

        Widget BuildSwitch(bool enabled, bool active) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(
                    child: new Center(
                        child: new Switch(
                            thumbColor: thumbColor,
                            value: active,
                            onChanged: enabled ? _ => { } : null)))));

        tester.PumpWidget(BuildSwitch(enabled: false, active: false));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: MaterialColors.Black12,
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: inactiveDisabledThumbColor));

        tester.PumpWidget(BuildSwitch(enabled: false, active: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: MaterialColors.Black12,
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: activeDisabledThumbColor));

        tester.PumpWidget(BuildSwitch(enabled: true, active: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    // Black with 32% opacity,
                    color: new Color(0x52000000),
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: inactiveEnabledThumbColor));

        tester.PumpWidget(BuildSwitch(enabled: false, active: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: MaterialColors.Black12,
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: inactiveDisabledThumbColor));
    }

    [Fact(DisplayName = "Material3 - Switch thumb color resolves in active/enabled states")]
    public void Material3SwitchThumbColorResolvesInActiveEnabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        ColorScheme colors = themeData.ColorScheme;
        var activeEnabledThumbColor = new Color(0xFF000001);
        var activeDisabledThumbColor = new Color(0xFF000002);
        var inactiveEnabledThumbColor = new Color(0xFF000003);
        var inactiveDisabledThumbColor = new Color(0xFF000004);

        Color GetThumbColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activeDisabledThumbColor;
                }

                return inactiveDisabledThumbColor;
            }

            if (states.Contains(WidgetState.Selected))
            {
                return activeEnabledThumbColor;
            }

            return inactiveEnabledThumbColor;
        }

        WidgetStateColor thumbColor = WidgetStateColor.ResolveWith(GetThumbColor);

        Widget BuildSwitch(bool enabled, bool active) => new Theme(
            data: themeData,
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(
                    child: new Center(
                        child: new Switch(
                            thumbColor: thumbColor,
                            value: active,
                            onChanged: enabled ? _ => { } : null)))));

        tester.PumpWidget(BuildSwitch(enabled: false, active: false));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.SurfaceContainerHighest.WithOpacity(0.12),
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect(
                    style: PaintingStyle.Stroke,
                    color: colors.OnSurface.WithOpacity(0.12),
                    rrect: RRect.FromLTRBR(5.0, 9.0, 55.0, 39.0, Radius.Circular(16.0)))
                .RRect(color: inactiveDisabledThumbColor));

        tester.PumpWidget(BuildSwitch(enabled: false, active: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.OnSurface.WithOpacity(0.12),
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect()
                .RRect(color: activeDisabledThumbColor));

        tester.PumpWidget(BuildSwitch(enabled: true, active: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.SurfaceContainerHighest,
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect()
                .RRect(color: inactiveEnabledThumbColor));

        tester.PumpWidget(BuildSwitch(enabled: true, active: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.Primary,
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect()
                .RRect(color: activeEnabledThumbColor));
    }

    [Fact(DisplayName = "Material2 - Switch thumb color resolves in hovered/focused states")]
    public void Material2SwitchThumbColorResolvesInHoveredFocusedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Switch");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredThumbColor = new Color(0xFF000001);
        var focusedThumbColor = new Color(0xFF000002);

        Color GetThumbColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredThumbColor;
            }

            if (states.Contains(WidgetState.Focused))
            {
                return focusedThumbColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor thumbColor = WidgetStateColor.ResolveWith(GetThumbColor);

        Widget BuildSwitch() => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new Switch(
                        focusNode: focusNode,
                        autofocus: true,
                        value: true,
                        thumbColor: thumbColor,
                        onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: new Color(0x802196f3),
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .Circle()
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: focusedThumbColor));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: new Color(0x802196f3),
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .Circle()
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: hoveredThumbColor));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material3 - Switch thumb color resolves in hovered/focused states")]
    public void Material3SwitchThumbColorResolvesInHoveredFocusedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        ColorScheme colors = themeData.ColorScheme;
        var focusNode = new FocusNode(debugLabel: "Switch");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredThumbColor = new Color(0xFF000001);
        var focusedThumbColor = new Color(0xFF000002);

        Color GetThumbColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredThumbColor;
            }

            if (states.Contains(WidgetState.Focused))
            {
                return focusedThumbColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor thumbColor = WidgetStateColor.ResolveWith(GetThumbColor);

        Widget BuildSwitch() => new MaterialApp(
            theme: themeData,
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(
                    child: new Center(
                        child: new Switch(
                            focusNode: focusNode,
                            autofocus: true,
                            value: true,
                            thumbColor: thumbColor,
                            onChanged: _ => { })))));

        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.Primary,
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .Circle(color: colors.Primary.WithOpacity(0.1))
                .RRect(color: focusedThumbColor));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: colors.Primary,
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .Circle(color: colors.Primary.WithOpacity(0.08))
                .RRect(color: hoveredThumbColor));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material2 - Track color resolves in active/enabled states")]
    public void Material2TrackColorResolvesInActiveEnabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeEnabledTrackColor = new Color(0xFF000001);
        var activeDisabledTrackColor = new Color(0xFF000002);
        var inactiveEnabledTrackColor = new Color(0xFF000003);
        var inactiveDisabledTrackColor = new Color(0xFF000004);

        Color GetTrackColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activeDisabledTrackColor;
                }

                return inactiveDisabledTrackColor;
            }

            if (states.Contains(WidgetState.Selected))
            {
                return activeEnabledTrackColor;
            }

            return inactiveEnabledTrackColor;
        }

        WidgetStateColor trackColor = WidgetStateColor.ResolveWith(GetTrackColor);

        Widget BuildSwitch(bool enabled, bool active) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new Switch(
                        trackColor: trackColor,
                        value: active,
                        onChanged: enabled ? _ => { } : null))));

        tester.PumpWidget(BuildSwitch(enabled: false, active: false));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: inactiveDisabledTrackColor,
                rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0))));

        tester.PumpWidget(BuildSwitch(enabled: false, active: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: activeDisabledTrackColor,
                rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0))));

        tester.PumpWidget(BuildSwitch(enabled: true, active: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: inactiveEnabledTrackColor,
                rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0))));

        tester.PumpWidget(BuildSwitch(enabled: false, active: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: inactiveDisabledTrackColor,
                rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0))));
    }

    [Fact(DisplayName = "Material3 - Track color resolves in active/enabled states")]
    public void Material3TrackColorResolvesInActiveEnabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        var activeEnabledTrackColor = new Color(0xFF000001);
        var activeDisabledTrackColor = new Color(0xFF000002);
        var inactiveEnabledTrackColor = new Color(0xFF000003);
        var inactiveDisabledTrackColor = new Color(0xFF000004);

        Color GetTrackColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activeDisabledTrackColor;
                }

                return inactiveDisabledTrackColor;
            }

            if (states.Contains(WidgetState.Selected))
            {
                return activeEnabledTrackColor;
            }

            return inactiveEnabledTrackColor;
        }

        WidgetStateColor trackColor = WidgetStateColor.ResolveWith(GetTrackColor);

        Widget BuildSwitch(bool enabled, bool active) => new Theme(
            data: themeData,
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(
                    child: new Center(
                        child: new Switch(
                            trackColor: trackColor,
                            value: active,
                            onChanged: enabled ? _ => { } : null)))));

        tester.PumpWidget(BuildSwitch(enabled: false, active: false));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: inactiveDisabledTrackColor,
                rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0))));

        tester.PumpWidget(BuildSwitch(enabled: false, active: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: activeDisabledTrackColor,
                rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0))));

        tester.PumpWidget(BuildSwitch(enabled: true, active: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: inactiveEnabledTrackColor,
                rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0))));

        tester.PumpWidget(BuildSwitch(enabled: true, active: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: activeEnabledTrackColor,
                rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0))));
    }

    [Fact(DisplayName = "Material2 - Switch track color resolves in hovered/focused states")]
    public void Material2SwitchTrackColorResolvesInHoveredFocusedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Switch");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredTrackColor = new Color(0xFF000001);
        var focusedTrackColor = new Color(0xFF000002);

        Color GetTrackColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredTrackColor;
            }

            if (states.Contains(WidgetState.Focused))
            {
                return focusedTrackColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor trackColor = WidgetStateColor.ResolveWith(GetTrackColor);

        Widget BuildSwitch() => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(
                    child: new Center(
                        child: new Switch(
                            focusNode: focusNode,
                            autofocus: true,
                            value: true,
                            trackColor: trackColor,
                            onChanged: _ => { })))));

        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: focusedTrackColor,
                rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0))));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: hoveredTrackColor,
                rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0))));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material3 - Switch track color resolves in hovered/focused states")]
    public void Material3SwitchTrackColorResolvesInHoveredFocusedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        var focusNode = new FocusNode(debugLabel: "Switch");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredTrackColor = new Color(0xFF000001);
        var focusedTrackColor = new Color(0xFF000002);

        Color GetTrackColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredTrackColor;
            }

            if (states.Contains(WidgetState.Focused))
            {
                return focusedTrackColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor trackColor = WidgetStateColor.ResolveWith(GetTrackColor);

        Widget BuildSwitch() => new Theme(
            data: themeData,
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(
                    child: new Center(
                        child: new Switch(
                            focusNode: focusNode,
                            autofocus: true,
                            value: true,
                            trackColor: trackColor,
                            onChanged: _ => { })))));

        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: focusedTrackColor,
                rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0))));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(
                color: hoveredTrackColor,
                rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0))));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material2 - Switch thumb color is blended against surface color")]
    public void Material2SwitchThumbColorIsBlendedAgainstSurfaceColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color activeDisabledThumbColor = MaterialColors.Blue.WithOpacity(.60);
        var theme = new ThemeData(brightness: Brightness.Light, useMaterial3: false);

        Color GetThumbColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return activeDisabledThumbColor;
            }

            return MaterialColors.Black;
        }

        WidgetStateColor thumbColor = WidgetStateColor.ResolveWith(GetThumbColor);

        Widget BuildSwitch(bool enabled, bool active) => new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Theme(
                data: theme,
                child: new Material.Material(
                    child: new Center(
                        child: new Switch(
                            thumbColor: thumbColor,
                            value: active,
                            onChanged: enabled ? _ => { } : null)))));

        tester.PumpWidget(BuildSwitch(enabled: false, active: true));

        Color expectedThumbColor = Color.AlphaBlend(activeDisabledThumbColor, theme.ColorScheme.Surface);

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: MaterialColors.Black12,
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: expectedThumbColor));
    }

    [Fact(DisplayName = "Material3 - Switch thumb color is blended against surface color")]
    public void Material3SwitchThumbColorIsBlendedAgainstSurfaceColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color activeDisabledThumbColor = MaterialColors.Blue.WithOpacity(.60);
        var theme = new ThemeData();
        ColorScheme colors = theme.ColorScheme;

        Color GetThumbColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return activeDisabledThumbColor;
            }

            return MaterialColors.Black;
        }

        WidgetStateColor thumbColor = WidgetStateColor.ResolveWith(GetThumbColor);

        Widget BuildSwitch(bool enabled, bool active) => new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Theme(
                data: theme,
                child: new Material.Material(
                    child: new Center(
                        child: new Switch(
                            thumbColor: thumbColor,
                            value: active,
                            onChanged: enabled ? _ => { } : null)))));

        tester.PumpWidget(BuildSwitch(enabled: false, active: true));

        Color expectedThumbColor = Color.AlphaBlend(activeDisabledThumbColor, theme.ColorScheme.Surface);

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: colors.OnSurface.WithOpacity(0.12),
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect()
                .RRect(color: expectedThumbColor));
    }

    [Fact(DisplayName = "Switch overlay color resolves in active/pressed/focused/hovered states")]
    public void SwitchOverlayColorResolvesInActivePressedFocusedHoveredStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Switch");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var activeThumbColor = new Color(0xFF000000);
        var inactiveThumbColor = new Color(0xFF000010);
        var activePressedOverlayColor = new Color(0xFF000001);
        var inactivePressedOverlayColor = new Color(0xFF000002);
        var hoverOverlayColor = new Color(0xFF000003);
        var focusOverlayColor = new Color(0xFF000004);
        var hoverColor = new Color(0xFF000005);
        var focusColor = new Color(0xFF000006);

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

            if (states.Contains(WidgetState.Hovered))
            {
                return hoverOverlayColor;
            }

            if (states.Contains(WidgetState.Focused))
            {
                return focusOverlayColor;
            }

            return null;
        }

        const double splashRadius = 24.0;

        Widget BuildSwitch(bool active = false, bool focused = false, bool useOverlay = true) => new MaterialApp(
            theme: ThemeValue,
            home: new Scaffold(
                body: new Switch(
                    focusNode: focusNode,
                    autofocus: focused,
                    value: active,
                    onChanged: _ => { },
                    thumbColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return activeThumbColor;
                        }

                        return inactiveThumbColor;
                    }),
                    overlayColor: useOverlay ? WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor) : null,
                    hoverColor: hoverColor,
                    focusColor: focusColor,
                    splashRadius: splashRadius)));

        // test inactive Switch, and overlayColor is set to null.
        tester.PumpWidget(BuildSwitch(useOverlay: false));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect()
                .Circle(
                    color: inactiveThumbColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha),
                    radius: splashRadius));

        // test active Switch, and overlayColor is set to null.
        tester.PumpWidget(BuildSwitch(active: true, useOverlay: false));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect()
                .Circle(
                    color: activeThumbColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha),
                    radius: splashRadius));

        // test inactive Switch with an overlayColor
        tester.PumpWidget(BuildSwitch());
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().Circle(color: inactivePressedOverlayColor, radius: splashRadius));

        // test active Switch with an overlayColor
        tester.PumpWidget(BuildSwitch(active: true));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().Circle(color: activePressedOverlayColor, radius: splashRadius));

        tester.PumpWidget(BuildSwitch(focused: true));
        tester.PumpAndSettle();

        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().Circle(color: focusOverlayColor, radius: splashRadius));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().Circle(color: hoverOverlayColor, radius: splashRadius));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Do not crash when widget disappears while pointer is down")]
    public void DoNotCrashWhenWidgetDisappearsWhilePointerIsDown()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSwitch(bool show) => new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(child: show ? new Switch(value: true, onChanged: _ => { }) : new Container())));

        tester.PumpWidget(BuildSwitch(true));
        Offset center = tester.GetCenter(Find.ByType<Switch>());
        // Put a pointer down on the screen.
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump();
        // While the pointer is down, the widget disappears.
        tester.PumpWidget(BuildSwitch(false));
        Finds.Nothing(Find.ByType<Switch>());
        // Release pointer after widget disappeared.
        gesture.Up();
    }

    [Theory(DisplayName = "Switch does not throw when first painted while its press reaction is reversing")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void SwitchDoesNotThrowWhenFirstPaintedWhileItsPressReactionIsReversing(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/179532.
        bool value = false;
        bool visible = false;
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(builder: (context, setState) =>
                    {
                        // Opacity(0) lays out and hit tests the switch, but does not paint it.
                        return new Opacity(
                            opacity: visible ? 1.0 : 0.0,
                            // Switch.adaptive covers both the Material and the Cupertino
                            // painting paths across the platform variants.
                            child: Switch.Adaptive(
                                value: value,
                                onChanged: newValue => setState(() =>
                                {
                                    value = newValue;
                                    visible = true;
                                })));
                    })))));

        // Press and hold so that the press reaction starts.
        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.ByType<Switch>()), PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);
        tester.Pump(TimeSpan.FromMilliseconds(50));

        // Releasing the pointer reverses the press reaction and toggles the switch,
        // which makes it visible.
        gesture.Up();
        ToggleableState switchState = tester.State<ToggleableState>(Find.ByWidgetPredicate(
            widget => widget is MaterialSwitch));
        Assert.Equal(AnimationStatus.Reverse, switchState.Reaction.Status);
        Assert.True(value);

        // Paint the switch for the first time.
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Theory(DisplayName = "Switch does not throw when first painted during its toggle animation")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void SwitchDoesNotThrowWhenFirstPaintedDuringItsToggleAnimation(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/179532.
        bool value = false;
        bool visible = false;
        StateSetter stateSetter = null!;
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(builder: (context, setState) =>
                    {
                        stateSetter = setState;
                        // Opacity(0) lays out the switch, but does not paint it.
                        return new Opacity(
                            opacity: visible ? 1.0 : 0.0,
                            // Switch.adaptive covers both the Material and the Cupertino
                            // painting paths across the platform variants.
                            child: Switch.Adaptive(value: value, onChanged: newValue => { }));
                    })))));

        // Start the toggle animation while the switch has never been painted.
        stateSetter(() => value = true);
        tester.Pump();
        tester.Pump(); // First tick of the toggle animation.
        tester.Pump(TimeSpan.FromMilliseconds(50));
        ToggleableState switchState = tester.State<ToggleableState>(Find.ByWidgetPredicate(
            widget => widget is MaterialSwitch));
        Assert.True(switchState.Position.Value > 0.0);
        Assert.True(switchState.Position.Value < 1.0);

        // Paint the switch for the first time, in the middle of the toggle animation.
        stateSetter(() => visible = true);
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "disabled switch shows tooltip")]
    public void DisabledSwitchShowsTooltip()
    {
        using FrameworkDartTester tester = CreateTester();
        const string longPressTooltip = "long press tooltip";
        const string tapTooltip = "tap tooltip";
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Tooltip(message: longPressTooltip, child: new Switch(onChanged: null, value: true)))));

        // Default tooltip shows up after long pressed.
        Finder tooltip0 = Find.ByType<Tooltip>();
        Finds.Nothing(Find.Text(longPressTooltip));

        tester.Tap(tooltip0);
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.Nothing(Find.Text(longPressTooltip));

        TestGesture gestureLongPress = tester.StartGesture(tester.GetCenter(tooltip0), PointerDeviceKind.Touch);
        tester.Pump();
        tester.Pump(GestureConstants.LongPressTimeout);
        gestureLongPress.Up();
        tester.Pump();

        Finds.OneWidget(Find.Text(longPressTooltip));

        // Tooltip shows up after tapping when set triggerMode to TooltipTriggerMode.tap.
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Tooltip(
                    triggerMode: TooltipTriggerMode.Tap,
                    message: tapTooltip,
                    child: new Switch(onChanged: null, value: true)))));

        tester.Pump(TimeSpan.FromDays(1));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(tapTooltip));
        Finds.Nothing(Find.Text(longPressTooltip));

        Finder tooltip1 = Find.ByType<Tooltip>();
        tester.Tap(tooltip1);
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.Text(tapTooltip));
    }

    private readonly RasterImage _image = TestImageProvider.CreateTestImage(width: 100, height: 100);

    [Fact(DisplayName = "with image thumb image shows up")]
    public void WithImageThumbImageShowsUp()
    {
        using FrameworkDartTester tester = CreateTester();
        ImageCache.Shared.Clear();
        ImageCache.Shared.ClearLiveImages();
        var provider1 = new TestImageProvider();
        var provider2 = new TestImageProvider();

        Assert.Equal(0, provider1.LoadCallCount);
        Assert.Equal(0, provider2.LoadCallCount);

        bool value1 = true;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new StatefulBuilder(
                builder: (context, setState) => new Material.Material(
                    child: new Switch(
                        activeThumbImage: provider1,
                        inactiveThumbImage: provider2,
                        value: value1,
                        onChanged: val => setState(() => value1 = val))))));

        Assert.Equal(1, provider1.LoadCallCount);
        Assert.Equal(0, provider2.LoadCallCount);
        Assert.Equal(1, ImageCache.Shared.LiveImageCount);
        tester.Tap(Find.ByType<Switch>());
        tester.PumpAndSettle();
        Assert.Equal(1, provider1.LoadCallCount);
        Assert.Equal(1, provider2.LoadCallCount);
        Assert.Equal(2, ImageCache.Shared.LiveImageCount);
    }

    [Fact(DisplayName = "with image do not crash when imageProvider completes after Switch is disposed")]
    public void WithImageDoNotCrashWhenImageProviderCompletesAfterSwitchIsDisposed()
    {
        using FrameworkDartTester tester = CreateTester();
        var imageProvider = new DelayedImageProvider(_image);

        tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(
                    child: new Switch(value: true, onChanged: null, inactiveThumbImage: imageProvider)))));

        Finds.OneWidget(Find.ByType<Switch>());

        // Dispose the switch by taking down the tree.
        tester.PumpWidget(new Container());
        Finds.Nothing(Find.ByType<Switch>());

        imageProvider.Complete();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "with image do not crash when previous imageProvider completes after Switch is disposed")]
    public void WithImageDoNotCrashWhenPreviousImageProviderCompletesAfterSwitchIsDisposed()
    {
        using FrameworkDartTester tester = CreateTester();
        var imageProvider1 = new DelayedImageProvider(_image);
        var imageProvider2 = new DelayedImageProvider(_image);

        void BuildSwitch(ImageProvider imageProvider) => tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(
                    child: new Switch(value: true, onChanged: null, inactiveThumbImage: imageProvider)))));

        BuildSwitch(imageProvider1);
        Finds.OneWidget(Find.ByType<Switch>());
        // Replace the ImageProvider.
        BuildSwitch(imageProvider2);
        Finds.OneWidget(Find.ByType<Switch>());

        // Dispose the switch by taking down the tree.
        tester.PumpWidget(new Container());
        Finds.Nothing(Find.ByType<Switch>());

        // Completing the replaced ImageProvider shouldn't crash.
        imageProvider1.Complete();
        Assert.Null(tester.TakeException());

        imageProvider2.Complete();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Switch M3 only tests M3 Switch has a 300-millisecond animation in total")]
    public void SwitchM3OnlyTestsM3SwitchHasA300MillisecondAnimationInTotal()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        bool value = false;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));
        Assert.False(value);

        Rect switchRect = tester.GetRect(Find.ByType<Switch>());
        TestGesture gesture = tester.StartGesture(switchRect.CenterLeft, PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // M2 animation duration
        Assert.True(tester.HasRunningAnimations);
        tester.Pump(TimeSpan.FromMilliseconds(101));
        Assert.False(tester.HasRunningAnimations);
    }

    [Fact(DisplayName = "Switch M3 only tests M3 Switch has a stadium shape in the middle of the track")]
    public void SwitchM3OnlyTestsM3SwitchHasAStadiumShapeInTheMiddleOfTheTrack()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(colorSchemeSeed: MaterialColors.DeepPurple);
        bool value = false;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));
        Assert.False(value);

        Rect switchRect = tester.GetRect(Find.ByType<Switch>());
        TestGesture gesture = tester.StartGesture(switchRect.CenterLeft, PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // After 33 milliseconds, the switch thumb moves to the middle
        // and has a stadium shape with a size of (34x22).
        tester.Pump(TimeSpan.FromMilliseconds(33));
        Assert.True(tester.HasRunningAnimations);
    }

    [Fact(DisplayName = "Switch M3 only tests M3 Switch thumb bounces in the end of the animation")]
    public void SwitchM3OnlyTestsM3SwitchThumbBouncesInTheEndOfTheAnimation()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        bool value = false;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                value: value,
                                onChanged: newValue => setState(() => value = newValue))))))));
        Assert.False(value);

        Rect switchRect = tester.GetRect(Find.ByType<Switch>());
        TestGesture gesture = tester.StartGesture(switchRect.CenterLeft, PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        // The value on y axis is greater than 1 when t > 0.375
        // 300 * 0.375 = 112.5
        tester.Pump(TimeSpan.FromMilliseconds(113));
        ToggleableState state = tester.State<ToggleableState>(Find.Descendant(
            of: Find.ByType<Switch>(),
            matching: Find.ByWidgetPredicate(widget => widget is MaterialSwitch)));
        Assert.True(tester.HasRunningAnimations);
        Assert.True(state.Position.Value > 1);
    }

    [Theory(DisplayName = "Switch M3 only tests Switch thumb shows correct pressed color - M3")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void SwitchM3OnlyTestsSwitchThumbShowsCorrectPressedColorM3(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        ColorScheme colors = themeData.ColorScheme;
        Widget BuildApp(bool enabled = true, bool value = true) => new MaterialApp(
            theme: themeData,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Switch(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null)))));

        tester.PumpWidget(BuildApp());
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    // track color
                    color: colors.Primary,
                    style: PaintingStyle.Fill)
                .RRect(
                    // track outline color
                    color: MaterialColors.Transparent,
                    style: PaintingStyle.Stroke)
                .RRect(
                    color: colors.PrimaryContainer,
                    rrect: RRect.FromLTRBR(26.0, 10.0, 54.0, 38.0, Radius.Circular(14.0))));

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildApp(value: false));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    // track color
                    color: colors.SurfaceContainerHighest,
                    style: PaintingStyle.Fill)
                .RRect(
                    // track outline color
                    color: colors.Outline,
                    style: PaintingStyle.Stroke)
                .RRect(color: colors.OnSurfaceVariant));

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildApp(enabled: false));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    // track color
                    color: colors.OnSurface.WithOpacity(0.12),
                    style: PaintingStyle.Fill)
                .RRect(
                    // track outline color
                    color: MaterialColors.Transparent,
                    style: PaintingStyle.Stroke)
                .RRect(color: colors.Surface.WithOpacity(1.0)));

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildApp(enabled: false, value: false));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    // track color
                    color: colors.SurfaceContainerHighest.WithOpacity(0.12),
                    style: PaintingStyle.Fill)
                .RRect(
                    // track outline color
                    color: colors.OnSurface.WithOpacity(0.12),
                    style: PaintingStyle.Stroke)
                .RRect(color: Color.AlphaBlend(colors.OnSurface.WithOpacity(0.38), colors.Surface)));
    }

    [Fact(DisplayName = "Switch M3 only tests Track outline color resolves in active/enabled states")]
    public void SwitchM3OnlyTestsTrackOutlineColorResolvesInActiveEnabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeEnabledTrackOutlineColor = new Color(0xFF000001);
        var activeDisabledTrackOutlineColor = new Color(0xFF000002);
        var inactiveEnabledTrackOutlineColor = new Color(0xFF000003);
        var inactiveDisabledTrackOutlineColor = new Color(0xFF000004);

        Color GetTrackOutlineColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activeDisabledTrackOutlineColor;
                }

                return inactiveDisabledTrackOutlineColor;
            }

            if (states.Contains(WidgetState.Selected))
            {
                return activeEnabledTrackOutlineColor;
            }

            return inactiveEnabledTrackOutlineColor;
        }

        WidgetStateColor trackOutlineColor = WidgetStateColor.ResolveWith(GetTrackOutlineColor);

        Widget BuildSwitch(bool enabled, bool active) => new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Material.Material(
                child: new Center(
                    child: new Switch(
                        trackOutlineColor: trackOutlineColor,
                        value: active,
                        onChanged: enabled ? _ => { } : null))));

        tester.PumpWidget(BuildSwitch(enabled: false, active: false));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(color: inactiveDisabledTrackOutlineColor, style: PaintingStyle.Stroke));

        tester.PumpWidget(BuildSwitch(enabled: false, active: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(color: activeDisabledTrackOutlineColor, style: PaintingStyle.Stroke));

        tester.PumpWidget(BuildSwitch(enabled: true, active: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(style: PaintingStyle.Fill).RRect(color: inactiveEnabledTrackOutlineColor));

        tester.PumpWidget(BuildSwitch(enabled: true, active: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(style: PaintingStyle.Fill).RRect(color: activeEnabledTrackOutlineColor));
    }

    [Fact(DisplayName = "Switch M3 only tests Switch track outline color resolves in hovered/focused states")]
    public void SwitchM3OnlyTestsSwitchTrackOutlineColorResolvesInHoveredFocusedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Switch");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredTrackOutlineColor = new Color(0xFF000001);
        var focusedTrackOutlineColor = new Color(0xFF000002);

        Color GetTrackOutlineColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredTrackOutlineColor;
            }

            if (states.Contains(WidgetState.Focused))
            {
                return focusedTrackOutlineColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor trackOutlineColor = WidgetStateColor.ResolveWith(GetTrackOutlineColor);

        Widget BuildSwitch() => new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Material.Material(
                child: new Center(
                    child: new Switch(
                        focusNode: focusNode,
                        autofocus: true,
                        value: true,
                        trackOutlineColor: trackOutlineColor,
                        onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(color: focusedTrackOutlineColor, style: PaintingStyle.Stroke));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(color: hoveredTrackOutlineColor, style: PaintingStyle.Stroke));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Switch M3 only tests Track outline width resolves in active/enabled states")]
    public void SwitchM3OnlyTestsTrackOutlineWidthResolvesInActiveEnabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        const double activeEnabledTrackOutlineWidth = 1.0;
        const double activeDisabledTrackOutlineWidth = 2.0;
        const double inactiveEnabledTrackOutlineWidth = 3.0;
        const double inactiveDisabledTrackOutlineWidth = 4.0;

        double? GetTrackOutlineWidth(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activeDisabledTrackOutlineWidth;
                }

                return inactiveDisabledTrackOutlineWidth;
            }

            if (states.Contains(WidgetState.Selected))
            {
                return activeEnabledTrackOutlineWidth;
            }

            return inactiveEnabledTrackOutlineWidth;
        }

        WidgetStateProperty<double?> trackOutlineWidth = WidgetStateProperty<double?>.ResolveWith(
            GetTrackOutlineWidth);

        Widget BuildSwitch(bool enabled, bool active) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new Switch(
                        trackOutlineWidth: trackOutlineWidth,
                        value: active,
                        onChanged: enabled ? _ => { } : null))));

        tester.PumpWidget(BuildSwitch(enabled: false, active: false));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(strokeWidth: inactiveDisabledTrackOutlineWidth, style: PaintingStyle.Stroke));

        tester.PumpWidget(BuildSwitch(enabled: false, active: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(strokeWidth: activeDisabledTrackOutlineWidth, style: PaintingStyle.Stroke));

        tester.PumpWidget(BuildSwitch(enabled: true, active: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(strokeWidth: inactiveEnabledTrackOutlineWidth, style: PaintingStyle.Stroke));

        tester.PumpWidget(BuildSwitch(enabled: true, active: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(strokeWidth: activeEnabledTrackOutlineWidth, style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "Switch M3 only tests Switch track outline width resolves in hovered/focused states")]
    public void SwitchM3OnlyTestsSwitchTrackOutlineWidthResolvesInHoveredFocusedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Switch");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        const double hoveredTrackOutlineWidth = 4.0;
        const double focusedTrackOutlineWidth = 6.0;

        double? GetTrackOutlineWidth(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredTrackOutlineWidth;
            }

            if (states.Contains(WidgetState.Focused))
            {
                return focusedTrackOutlineWidth;
            }

            return 8.0;
        }

        WidgetStateProperty<double?> trackOutlineWidth = WidgetStateProperty<double?>.ResolveWith(
            GetTrackOutlineWidth);

        Widget BuildSwitch() => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new Switch(
                        focusNode: focusNode,
                        autofocus: true,
                        value: true,
                        trackOutlineWidth: trackOutlineWidth,
                        onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitch());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(strokeWidth: focusedTrackOutlineWidth, style: PaintingStyle.Stroke));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(strokeWidth: hoveredTrackOutlineWidth, style: PaintingStyle.Stroke));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Switch M3 only tests Switch can set icon - M3")]
    public void SwitchM3OnlyTestsSwitchCanSetIconM3()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(colorSchemeSeed: new Color(0xff6750a4), brightness: Brightness.Light);

        WidgetStateProperty<Icon?> ThumbIcon(Icon? activeIcon, Icon? inactiveIcon) =>
            WidgetStateProperty<Icon?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Selected))
            {
                return activeIcon;
            }

            return inactiveIcon;
        });

        Widget BuildSwitch(bool enabled, bool active, Icon? activeIcon = null, Icon? inactiveIcon = null) => new Theme(
            data: themeData,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(
                    child: new Center(
                        child: new Switch(
                            thumbIcon: ThumbIcon(activeIcon, inactiveIcon),
                            value: active,
                            onChanged: enabled ? _ => { } : null)))));

        // active icon shows when switch is on.
        tester.PumpWidget(BuildSwitch(enabled: true, active: true, activeIcon: new Icon(Icons.Close)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().Paragraph(offset: new Offset(32.0, 16.0)));

        // inactive icon shows when switch is off.
        tester.PumpWidget(BuildSwitch(enabled: true, active: false, inactiveIcon: new Icon(Icons.Close)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect().Paragraph(offset: new Offset(12.0, 16.0)));

        // active icon doesn't show when switch is off.
        tester.PumpWidget(BuildSwitch(enabled: true, active: false, activeIcon: new Icon(Icons.Check)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect());

        // inactive icon doesn't show when switch is on.
        tester.PumpWidget(BuildSwitch(enabled: true, active: true, inactiveIcon: new Icon(Icons.Check)));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().Restore());

        // without icon
        tester.PumpWidget(BuildSwitch(enabled: true, active: false));
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect().Restore());
    }

    [Fact(DisplayName = "Switch.adaptive(Cupertino) is focusable and has correct focus color")]
    public void SwitchAdaptiveCupertinoIsFocusableAndHasCorrectFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Switch.adaptive");
        AddTearDown(() => focusNode.Dispose());
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool value = true;
        var focusColor = new Color(0xffff0000);

        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.IOS),
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => new Center(
                        child: Switch.Adaptive(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                            focusColor: focusColor,
                            focusNode: focusNode,
                            autofocus: true)))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();

        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            Find.ByType<Switch>(),
            PaintPattern.Paints
                .RRect(color: new Color(0xff34c759))
                .RRect(color: new Color(0x00000000))
                .RRect(color: focusColor)
                .ClipRRect()
                .RRect(color: new Color(0x26000000))
                .RRect(color: new Color(0x0f000000))
                .RRect(color: new Color(0x0a000000))
                .RRect(color: new Color(0xffffffff)));

        // Check the false value.
        value = false;
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();

        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            Find.ByType<Switch>(),
            PaintPattern.Paints
                .RRect(color: new Color(0x28787880))
                .RRect(color: new Color(0x00000000))
                .RRect(color: focusColor)
                .ClipRRect()
                .RRect(color: new Color(0x26000000))
                .RRect(color: new Color(0x0f000000))
                .RRect(color: new Color(0x0a000000))
                .RRect(color: new Color(0xffffffff)));

        // Check what happens when disabled.
        value = false;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();

        Assert.False(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            Find.ByType<Switch>(),
            PaintPattern.Paints
                .RRect(color: new Color(0x28787880))
                .ClipRRect()
                .RRect(color: new Color(0x26000000))
                .RRect(color: new Color(0x0f000000))
                .RRect(color: new Color(0x0a000000))
                .RRect(color: new Color(0xffffffff)));
    }

    [Fact(DisplayName = "Switch.onFocusChange callback")]
    public void SwitchOnFocusChangeCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Switch");
        bool focused = false;
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new Switch(
                        value: true,
                        focusNode: focusNode,
                        onFocusChange: value => focused = value,
                        onChanged: newValue => { })))));

        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(focused);
        Assert.True(focusNode.HasFocus);

        focusNode.Unfocus();
        tester.Pump();
        Assert.False(focused);
        Assert.False(focusNode.HasFocus);

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Switch.padding is respected")]
    public void SwitchPaddingIsRespected()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSwitch(EdgeInsets? padding = null) => new MaterialApp(
            home: new Material.Material(
                child: new Center(child: new Switch(padding: padding, value: true, onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitch());

        Assert.Equal(new Size(60.0, 48.0), tester.GetSize(Find.ByType<Switch>()));

        tester.PumpWidget(BuildSwitch(padding: EdgeInsets.Zero));

        Assert.Equal(new Size(52.0, 48.0), tester.GetSize(Find.ByType<Switch>()));

        tester.PumpWidget(BuildSwitch(padding: EdgeInsets.All(4.0)));

        Assert.Equal(new Size(60.0, 56.0), tester.GetSize(Find.ByType<Switch>()));
    }

    [Fact(DisplayName = "Material2 - Switch activeThumbColor")]
    public void Material2SwitchActiveThumbColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeColor = new Color(0xffff0000);
        var activeThumbColor = new Color(0xff00ff00);
        var activeTrackColor = new Color(0xff0000ff);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: true,
                                onChanged: _ => { },
                                activeColor: activeColor,
                                activeThumbColor: activeThumbColor,
                                activeTrackColor: activeTrackColor)))))));

        Assert.Equal(activeThumbColor, tester.Widget<Switch>(Find.ByType<Switch>()).ActiveThumbColor);

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    color: activeTrackColor,
                    rrect: RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0)))
                .RRect(color: new Color(0x00000000))
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: activeThumbColor));
    }

    [Fact(DisplayName = "Material3 - Switch activeThumbColor")]
    public void Material3SwitchActiveThumbColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeColor = new Color(0xffff0000);
        var activeThumbColor = new Color(0xff00ff00);
        var activeTrackColor = new Color(0xff0000ff);

        tester.PumpWidget(new MaterialApp(
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: new Switch(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: true,
                                onChanged: _ => { },
                                activeColor: activeColor,
                                activeThumbColor: activeThumbColor,
                                activeTrackColor: activeTrackColor)))))));

        Assert.Equal(activeThumbColor, tester.Widget<Switch>(Find.ByType<Switch>()).ActiveThumbColor);

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: activeTrackColor,
                    rrect: RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0)))
                .RRect()
                .RRect(color: activeThumbColor));
    }

    [Fact(DisplayName = "Material2 - Switch.adaptive activeThumbColor")]
    public void Material2SwitchAdaptiveActiveThumbColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeColor = new Color(0xffff0000);
        var activeThumbColor = new Color(0xff00ff00);
        var activeTrackColor = new Color(0xff0000ff);

        Widget BuildFrame(TargetPlatform platform) => new MaterialApp(
            key: new UniqueKey(),
            theme: new ThemeData(platform: platform, useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: Switch.Adaptive(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: true,
                                onChanged: _ => { },
                                activeColor: activeColor,
                                activeThumbColor: activeThumbColor,
                                activeTrackColor: activeTrackColor))))));

        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            var trackRRect = platform == TargetPlatform.IOS
                ? RRect.FromLTRBR(4.0, 8.5, 55.0, 39.5, Radius.Circular(15.5))
                : RRect.FromLTRBR(4.0, 4.5, 55.0, 35.5, Radius.Circular(15.5));
            tester.PumpWidget(BuildFrame(platform));
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: activeTrackColor, rrect: trackRRect)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: activeThumbColor));
        }

        foreach (TargetPlatform platform in new TargetPlatform[]
        {
            TargetPlatform.Android,
            TargetPlatform.Fuchsia,
            TargetPlatform.Linux,
            TargetPlatform.Windows,
        })
        {
            var trackRRect = platform == TargetPlatform.Fuchsia || platform == TargetPlatform.Android
                ? RRect.FromLTRBR(13.0, 17.0, 46.0, 31.0, Radius.Circular(7.0))
                : RRect.FromLTRBR(13.0, 13.0, 46.0, 27.0, Radius.Circular(7.0));
            tester.PumpWidget(BuildFrame(platform));

            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: activeTrackColor, rrect: trackRRect)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x33000000))
                    .RRect(color: new Color(0x24000000))
                    .RRect(color: new Color(0x1f000000))
                    .RRect(color: activeThumbColor));
        }
    }

    [Fact(DisplayName = "Material3 - Switch.adaptive activeThumbColor")]
    public void Material3SwitchAdaptiveActiveThumbColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeColor = new Color(0xffff0000);
        var activeThumbColor = new Color(0xff00ff00);
        var activeTrackColor = new Color(0xff0000ff);

        Widget BuildFrame(TargetPlatform platform) => new MaterialApp(
            key: new UniqueKey(),
            theme: new ThemeData(platform: platform),
            home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Material.Material(
                        child: new Center(
                            child: Switch.Adaptive(
                                dragStartBehavior: DragStartBehavior.Down,
                                value: true,
                                onChanged: _ => { },
                                activeColor: activeColor,
                                activeThumbColor: activeThumbColor,
                                activeTrackColor: activeTrackColor))))));

        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            var trackRRect = platform == TargetPlatform.IOS
                ? RRect.FromLTRBR(4.5, 8.5, 55.5, 39.5, Radius.Circular(15.5))
                : RRect.FromLTRBR(4.5, 4.5, 55.5, 35.5, Radius.Circular(15.5));
            tester.PumpWidget(BuildFrame(platform));
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(color: activeTrackColor, rrect: trackRRect)
                    .RRect(color: new Color(0x00000000))
                    .RRect(color: new Color(0x26000000))
                    .RRect(color: new Color(0x0f000000))
                    .RRect(color: new Color(0x0a000000))
                    .RRect(color: activeThumbColor));
        }

        foreach (TargetPlatform platform in new TargetPlatform[]
        {
            TargetPlatform.Android,
            TargetPlatform.Fuchsia,
            TargetPlatform.Linux,
            TargetPlatform.Windows,
        })
        {
            var trackRRect = platform == TargetPlatform.Fuchsia || platform == TargetPlatform.Android
                ? RRect.FromLTRBR(4.0, 8.0, 56.0, 40.0, Radius.Circular(16.0))
                : RRect.FromLTRBR(4.0, 4.0, 56.0, 36.0, Radius.Circular(16.0));

            tester.PumpWidget(BuildFrame(platform));

            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints
                    .RRect(style: PaintingStyle.Fill, color: activeTrackColor, rrect: trackRRect)
                    .RRect()
                    .RRect(color: activeThumbColor));
        }
    }

    private sealed class SwitchThemeAdaptation : Adaptation<SwitchThemeData>
    {
        public SwitchThemeAdaptation()
        {
        }

        public override SwitchThemeData Adapt(ThemeData theme, SwitchThemeData defaultValue)
        {
            switch (theme.Platform)
            {
                case TargetPlatform.Android:
                case TargetPlatform.Fuchsia:
                case TargetPlatform.Windows:
                case TargetPlatform.Linux:
                    return defaultValue;
                default:
                    return new SwitchThemeData(
                        ThumbColor: new WidgetStatePropertyAll<Color?>(MaterialColors.LightGreen),
                        TrackColor: new WidgetStatePropertyAll<Color?>(MaterialColors.DeepPurple));
            }
        }
    }
}
