using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using Plumix.Cupertino;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/checkbox_list_tile_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class CheckboxListTileUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Widget BuildWrap(Widget child) => new MediaQuery(
        data: new MediaQueryData(),
        child: new Directionality(textDirection: TextDirection.Ltr, child: new Material.Material(child: child)));

    [Fact(DisplayName = "CheckboxListTile control test")]
    public void CheckboxListTileControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        List<object?> log = [];
        tester.PumpWidget(BuildWrap(
            child: new CheckboxListTile(
                value: true,
                onChanged: value => log.Add(value),
                title: new Text("Hello"))));
        tester.Tap(Find.Text("Hello"));
        log.Add("-");
        tester.Tap(Find.ByType<Checkbox>());
        Assert.Equal(new object?[] { false, "-", false }, log);
    }

    [Fact(DisplayName = "CheckboxListTile forwards statesController to ListTile")]
    public void CheckboxListTileForwardsStatesControllerToListTile()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new WidgetStatesController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new CheckboxListTile(
                    value: true,
                    onChanged: _ => { },
                    title: new Text("Checkbox"),
                    statesController: controller))));

        ListTile tile = tester.Widget<ListTile>(Find.ByType<ListTile>());
        Assert.Equal(controller, tile.StatesController);
    }

    [Fact(DisplayName = "Material2 - CheckboxListTile checkColor test")]
    public void Material2CheckboxListTileCheckColorTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var checkBoxBorderColor = new Color(0xff2196f3);
        var checkBoxCheckColor = new Color(0xffFFFFFF);

        Widget BuildFrame(Color? color) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new CheckboxListTile(value: true, checkColor: color, onChanged: value => { })));

        RenderBox GetCheckboxListTileRenderer() => tester.RenderObject<RenderBox>(Find.ByType<CheckboxListTile>());

        tester.PumpWidget(BuildFrame(null));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetCheckboxListTileRenderer(),
            PaintPattern.Paints.RRect(color: checkBoxBorderColor).Path(color: checkBoxCheckColor));

        checkBoxCheckColor = new Color(0xFF000000);

        tester.PumpWidget(BuildFrame(checkBoxCheckColor));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetCheckboxListTileRenderer(),
            PaintPattern.Paints.RRect(color: checkBoxBorderColor).Path(color: checkBoxCheckColor));
    }

    [Fact(DisplayName = "Material3 - CheckboxListTile checkColor test")]
    public void Material3CheckboxListTileCheckColorTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var checkBoxBorderColor = new Color(0xff6750a4);
        var checkBoxCheckColor = new Color(0xffFFFFFF);

        Widget BuildFrame(Color? color) => new MaterialApp(
            home: new Material.Material(
                child: new CheckboxListTile(value: true, checkColor: color, onChanged: value => { })));

        RenderBox GetCheckboxListTileRenderer() => tester.RenderObject<RenderBox>(Find.ByType<CheckboxListTile>());

        tester.PumpWidget(BuildFrame(null));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetCheckboxListTileRenderer(),
            PaintPattern.Paints.RRect(color: checkBoxBorderColor).Path(color: checkBoxCheckColor));

        checkBoxCheckColor = new Color(0xFF000000);

        tester.PumpWidget(BuildFrame(checkBoxCheckColor));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetCheckboxListTileRenderer(),
            PaintPattern.Paints.RRect(color: checkBoxBorderColor).Path(color: checkBoxCheckColor));
    }

    [Fact(DisplayName = "CheckboxListTile activeColor test")]
    public void CheckboxListTileActiveColorTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(Color? themeColor, Color? activeColor) => BuildWrap(
            child: new Theme(
                data: new ThemeData(
                    checkboxTheme: new CheckboxThemeData(
                        FillColor: WidgetStateProperty<Color?>.ResolveWith(
                            states => states.Contains(WidgetState.Selected) ? themeColor : null))),
                child: new CheckboxListTile(value: true, activeColor: activeColor, onChanged: value => { })));

        RenderBox GetCheckboxListTileRenderer() => tester.RenderObject<RenderBox>(Find.ByType<CheckboxListTile>());

        tester.PumpWidget(BuildFrame(new Color(0xFF000000), null));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxListTileRenderer(), PaintPattern.Paints.RRect(color: new Color(0xFF000000)));

        tester.PumpWidget(BuildFrame(new Color(0xFF000000), new Color(0xFFFFFFFF)));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxListTileRenderer(), PaintPattern.Paints.RRect(color: new Color(0xFFFFFFFF)));
    }

    [Fact(DisplayName = "CheckboxListTile can autofocus unless disabled.")]
    public void CheckboxListTileCanAutofocusUnlessDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey childKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(BuildWrap(
            child: new CheckboxListTile(
                value: true,
                onChanged: _ => { },
                title: new Text("Hello", key: childKey),
                autofocus: true)));

        tester.Pump();
        Assert.True(Focus.MaybeOf(childKey.CurrentContext!)!.HasPrimaryFocus);

        tester.PumpWidget(BuildWrap(
            child: new CheckboxListTile(
                value: true,
                onChanged: null,
                title: new Text("Hello", key: childKey),
                autofocus: true)));

        tester.Pump();
        Assert.False(Focus.MaybeOf(childKey.CurrentContext!)!.HasPrimaryFocus);
    }

    [Fact(DisplayName = "CheckboxListTile contentPadding test")]
    public void CheckboxListTileContentPaddingTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new CheckboxListTile(
                    value: false,
                    onChanged: null,
                    title: new Text("Title"),
                    contentPadding: EdgeInsets.FromLTRB(10, 18, 4, 2)))));

        Rect paddingRect = tester.GetRect(Find.ByType<SafeArea>());
        Rect checkboxRect = tester.GetRect(Find.ByType<Checkbox>());
        Rect titleRect = tester.GetRect(Find.Text("Title"));

        var tallerWidget = checkboxRect.Height > titleRect.Height ? checkboxRect : titleRect;

        // Check the offsets of Checkbox and title after padding is applied.
        Assert.Equal(checkboxRect.Right + 4, paddingRect.Right);
        Assert.Equal(titleRect.Left - 10, paddingRect.Left);

        // Calculate the remaining height from the default ListTile height.
        double remainingHeight = 56 - tallerWidget.Height;
        Assert.Equal(tallerWidget.Top - remainingHeight / 2 - 18, paddingRect.Top);
        Assert.Equal(tallerWidget.Bottom + remainingHeight / 2 + 2, paddingRect.Bottom);
    }

    [Fact(DisplayName = "CheckboxListTile tristate test")]
    public void CheckboxListTileTristateTest()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? value = false;
        bool tristate = false;

        tester.PumpWidget(new Material.Material(
            child: new StatefulBuilder(
                builder: (context, setState) => BuildWrap(
                    child: new CheckboxListTile(
                        title: new Text("Title"),
                        tristate: tristate,
                        value: value,
                        onChanged: v => setState(() => value = v))))));

        Assert.False(tester.Widget<Checkbox>(Find.ByType<Checkbox>()).Value);

        // Tap the checkbox when tristate is disabled.
        tester.Tap(Find.ByType<Checkbox>());
        tester.PumpAndSettle();
        Assert.True(value);

        tester.Tap(Find.ByType<Checkbox>());
        tester.PumpAndSettle();
        Assert.False(value);

        // Tap the listTile when tristate is disabled.
        tester.Tap(Find.ByType<ListTile>());
        tester.PumpAndSettle();
        Assert.True(value);

        tester.Tap(Find.ByType<ListTile>());
        tester.PumpAndSettle();
        Assert.False(value);

        // Enable tristate
        tristate = true;
        tester.PumpAndSettle();

        Assert.False(tester.Widget<Checkbox>(Find.ByType<Checkbox>()).Value);

        // Tap the checkbox when tristate is enabled.
        tester.Tap(Find.ByType<Checkbox>());
        tester.PumpAndSettle();
        Assert.True(value);

        tester.Tap(Find.ByType<Checkbox>());
        tester.PumpAndSettle();
        Assert.Null(value);

        tester.Tap(Find.ByType<Checkbox>());
        tester.PumpAndSettle();
        Assert.False(value);

        // Tap the listTile when tristate is enabled.
        tester.Tap(Find.ByType<ListTile>());
        tester.PumpAndSettle();
        Assert.True(value);

        tester.Tap(Find.ByType<ListTile>());
        tester.PumpAndSettle();
        Assert.Null(value);

        tester.Tap(Find.ByType<ListTile>());
        tester.PumpAndSettle();
        Assert.False(value);
    }

    [Fact(DisplayName = "CheckboxListTile respects shape")]
    public void CheckboxListTileRespectsShape()
    {
        using FrameworkDartTester tester = CreateTester();
        ShapeBorder shapeBorder = new RoundedRectangleBorder(
            borderRadius: BorderRadius.Horizontal(right: Radius.Circular(100)));

        tester.PumpWidget(BuildWrap(
            child: new CheckboxListTile(
                value: false,
                onChanged: null,
                title: new Text("Title"),
                shape: shapeBorder)));

        Assert.Equal(shapeBorder, tester.Widget<InkWell>(Find.ByType<InkWell>()).CustomBorder);
    }

    [Fact(DisplayName = "CheckboxListTile respects tileColor")]
    public void CheckboxListTileRespectsTileColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color tileColor = MaterialColors.Red.Shade500;

        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new CheckboxListTile(
                    value: false,
                    onChanged: null,
                    title: new Text("Title"),
                    tileColor: tileColor))));

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: tileColor));
    }

    [Fact(DisplayName = "CheckboxListTile respects selectedTileColor")]
    public void CheckboxListTileRespectsSelectedTileColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color selectedTileColor = MaterialColors.Green.Shade500;

        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new CheckboxListTile(
                    value: false,
                    onChanged: null,
                    title: new Text("Title"),
                    selected: true,
                    selectedTileColor: selectedTileColor))));

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: selectedTileColor));
    }

    [Fact(DisplayName = "CheckboxListTile selected item text Color")]
    public void CheckboxListTileSelectedItemTextColor()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/pull/76908
        var activeColor = new Color(0xff00ff00);

        Widget BuildFrame(Color? activeColor = null, Color? fillColor = null) => new MaterialApp(
            theme: new ThemeData(
                checkboxTheme: new CheckboxThemeData(
                    FillColor: WidgetStateProperty<Color?>.ResolveWith(
                        states => states.Contains(WidgetState.Selected) ? fillColor : null))),
            home: new Scaffold(
                body: new Center(
                    child: new CheckboxListTile(
                        activeColor: activeColor,
                        selected: true,
                        title: new Text("title"),
                        value: true,
                        onChanged: value => { }))));

        Color? TextColor(string text) => tester.RenderObject<RenderParagraph>(Find.Text(text)).Text.Style?.Color;

        tester.PumpWidget(BuildFrame(fillColor: activeColor));
        Assert.Equal(activeColor, TextColor("title"));

        tester.PumpWidget(BuildFrame(activeColor: activeColor));
        Assert.Equal(activeColor, TextColor("title"));
    }

    [Fact(DisplayName = "CheckboxListTile respects checkbox shape and side")]
    public void CheckboxListTileRespectsCheckboxShapeAndSide()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp(BorderSide side, OutlinedBorder shape) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new CheckboxListTile(
                            value: false,
                            onChanged: newValue => { },
                            side: side,
                            checkboxShape: shape)))));

        var border1 = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(5)));
        var side1 = new BorderSide(color: new Color(0xfff44336));
        tester.PumpWidget(BuildApp(side1, border1));
        Assert.Equal(side1, tester.Widget<CheckboxListTile>(Find.ByType<CheckboxListTile>()).Side);
        Assert.Equal(border1, tester.Widget<CheckboxListTile>(Find.ByType<CheckboxListTile>()).CheckboxShape);
        Assert.Equal(side1, tester.Widget<Checkbox>(Find.ByType<Checkbox>()).Side);
        Assert.Equal(border1, tester.Widget<Checkbox>(Find.ByType<Checkbox>()).Shape);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.DRRect(
                color: new Color(0xfff44336),
                outer: RRect.FromLTRBR(11.0, 11.0, 29.0, 29.0, Radius.Circular(5)),
                inner: RRect.FromLTRBR(12.0, 12.0, 28.0, 28.0, Radius.Circular(4))));
        var border2 = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(5)));
        var side2 = new BorderSide(width: 4.0, color: new Color(0xff424242));
        tester.PumpWidget(BuildApp(side2, border2));
        Assert.Equal(side2, tester.Widget<Checkbox>(Find.ByType<Checkbox>()).Side);
        Assert.Equal(border2, tester.Widget<Checkbox>(Find.ByType<Checkbox>()).Shape);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.DRRect(
                color: new Color(0xff424242),
                outer: RRect.FromLTRBR(11.0, 11.0, 29.0, 29.0, Radius.Circular(5)),
                inner: RRect.FromLTRBR(15.0, 15.0, 25.0, 25.0, Radius.Circular(1))));
    }

    [Fact(DisplayName = "CheckboxListTile respects visualDensity")]
    public void CheckboxListTileRespectsVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        void BuildTest(VisualDensity visualDensity) => tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new CheckboxListTile(
                    key: key,
                    value: false,
                    onChanged: value => { },
                    autofocus: true,
                    visualDensity: visualDensity))));

        BuildTest(VisualDensity.Standard);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(key));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800, 56), box.Size);
    }

    [Fact(DisplayName = "CheckboxListTile respects focusNode")]
    public void CheckboxListTileRespectsFocusNode()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey childKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new CheckboxListTile(
                    value: false,
                    title: new Text("A", key: childKey),
                    onChanged: value => { }))));

        tester.Pump();
        FocusNode tileNode = Focus.Of(childKey.CurrentContext!);
        tileNode.RequestFocus();
        tester.Pump(); // Let the focus take effect.
        Assert.True(Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);
        Assert.True(tileNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "CheckboxListTile onFocusChange callback")]
    public void CheckboxListTileOnFocusChangeCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        var node = new FocusNode(debugLabel: "CheckboxListTile onFocusChange");
        bool gotFocus = false;
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new CheckboxListTile(
                    value: true,
                    focusNode: node,
                    onFocusChange: focused => gotFocus = focused,
                    onChanged: value => { }))));

        node.RequestFocus();
        tester.Pump();
        Assert.True(gotFocus);
        Assert.True(node.HasFocus);

        node.Unfocus();
        tester.Pump();
        Assert.False(gotFocus);
        Assert.False(node.HasFocus);

        node.Dispose();
    }

    [Fact(DisplayName = "CheckboxListTile can be disabled")]
    public void CheckboxListTileCanBeDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? value = false;
        bool enabled = true;

        tester.PumpWidget(new Material.Material(
            child: new StatefulBuilder(
                builder: (context, setState) => BuildWrap(
                    child: new CheckboxListTile(
                        title: new Text("Title"),
                        enabled: enabled,
                        value: value,
                        onChanged: v => setState(() =>
                        {
                            value = v;
                            enabled = !enabled;
                        }))))));

        Finder checkbox = Find.ByType<Checkbox>();
        // verify initial values
        Assert.False(tester.Widget<Checkbox>(checkbox).Value);
        Assert.True(enabled);

        // Tap the checkbox to disable CheckboxListTile
        tester.Tap(checkbox);
        tester.PumpAndSettle();
        Assert.True(tester.Widget<Checkbox>(checkbox).Value);
        Assert.False(enabled);
        tester.Tap(checkbox);
        tester.PumpAndSettle();
        Assert.True(tester.Widget<Checkbox>(checkbox).Value);
    }

    [DebugOnlyFact(DisplayName = "CheckboxListTile respects mouseCursor when hovered")]
    public void CheckboxListTileRespectsMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test Checkbox() constructor
        tester.PumpWidget(BuildWrap(
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new CheckboxListTile(
                    mouseCursor: SystemMouseCursors.Text,
                    value: true,
                    onChanged: _ => { }))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<Checkbox>()));

        tester.Pump();

        gesture.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));

        // Test default cursor
        tester.PumpWidget(BuildWrap(child: new CheckboxListTile(value: true, onChanged: _ => { })));

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));

        // Test default cursor when disabled
        tester.PumpWidget(BuildWrap(
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new CheckboxListTile(value: true, onChanged: null))));

        gesture.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        // Test cursor when tristate
        tester.PumpWidget(BuildWrap(
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new CheckboxListTile(
                    value: null,
                    tristate: true,
                    onChanged: null,
                    mouseCursor: new SelectedGrabMouseCursor()))));

        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor(gesture));

        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "CheckboxListTile respects fillColor in enabled/disabled states")]
    public void CheckboxListTileRespectsFillColorInEnabledDisabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeEnabledFillColor = new Color(0xFF000001);
        var activeDisabledFillColor = new Color(0xFF000002);

        Color GetFillColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return activeDisabledFillColor;
            }

            return activeEnabledFillColor;
        }

        WidgetStateColor fillColor = WidgetStateColor.ResolveWith(GetFillColor);

        Widget BuildFrame(bool enabled) => BuildWrap(
            child: new CheckboxListTile(
                value: true,
                fillColor: fillColor,
                onChanged: enabled ? value => { } : null));

        RenderBox GetCheckboxRenderer() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        tester.PumpWidget(BuildFrame(enabled: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeEnabledFillColor));

        tester.PumpWidget(BuildFrame(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeDisabledFillColor));
    }

    [Fact(DisplayName = "CheckboxListTile respects fillColor in hovered state")]
    public void CheckboxListTileRespectsFillColorInHoveredState()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredFillColor = new Color(0xFF000001);

        Color GetFillColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredFillColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor fillColor = WidgetStateColor.ResolveWith(GetFillColor);

        Widget BuildFrame() => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) =>
                    new CheckboxListTile(value: true, fillColor: fillColor, onChanged: value => { })));

        RenderBox GetCheckboxRenderer() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: hoveredFillColor));
    }

    [Fact(DisplayName = "CheckboxListTile respects hoverColor")]
    public void CheckboxListTileRespectsHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool? value = true;
        Widget BuildApp(bool enabled = true) => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new CheckboxListTile(
                    value: value,
                    onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                    hoverColor: MaterialColors.Orange[500])));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .Path(style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Orange[500])
                .RRect(style: PaintingStyle.Fill)
                .Path(style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // Check what happens when disabled.
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .Path(style: PaintingStyle.Stroke, strokeWidth: 2.0));
    }

    [Fact(DisplayName = "Material2 - CheckboxListTile respects overlayColor in active/pressed/hovered states")]
    public void Material2CheckboxListTileRespectsOverlayColorInActivePressedHoveredStates()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var fillColor = new Color(0xFF000000);
        var activePressedOverlayColor = new Color(0xFF000001);
        var inactivePressedOverlayColor = new Color(0xFF000002);
        var hoverOverlayColor = new Color(0xFF000003);
        var hoverColor = new Color(0xFF000005);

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

            return null;
        }

        const double splashRadius = 24.0;

        Widget BuildCheckbox(bool active = false, bool useOverlay = true) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new CheckboxListTile(
                    value: active,
                    onChanged: _ => { },
                    fillColor: new WidgetStatePropertyAll<Color?>(fillColor),
                    overlayColor: useOverlay ? WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor) : null,
                    hoverColor: hoverColor,
                    splashRadius: splashRadius)));

        tester.PumpWidget(BuildCheckbox(useOverlay: false));
        TestGesture gesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle()
                .Circle(color: fillColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha), radius: splashRadius));

        tester.PumpWidget(BuildCheckbox(active: true, useOverlay: false));
        TestGesture gesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle()
                .Circle(color: fillColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha), radius: splashRadius));

        tester.PumpWidget(BuildCheckbox());
        TestGesture gesture3 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle().Circle(color: inactivePressedOverlayColor, radius: splashRadius));

        tester.PumpWidget(BuildCheckbox(active: true));
        TestGesture gesture4 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle().Circle(color: activePressedOverlayColor, radius: splashRadius));

        // Start hovering
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildCheckbox());
        tester.PumpAndSettle();

        TestGesture gesture5 = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture5.AddPointer();
        gesture5.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: hoverOverlayColor, radius: splashRadius));

        // Finish gestures to release resources.
        gesture1.Up();
        gesture2.Up();
        gesture3.Up();
        gesture4.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Material3 - CheckboxListTile respects overlayColor in active/pressed/hovered states")]
    public void Material3CheckboxListTileRespectsOverlayColorInActivePressedHoveredStates()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var fillColor = new Color(0xFF000000);
        var activePressedOverlayColor = new Color(0xFF000001);
        var inactivePressedOverlayColor = new Color(0xFF000002);
        var hoverOverlayColor = new Color(0xFF000003);
        var hoverColor = new Color(0xFF000005);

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

            return null;
        }

        const double splashRadius = 24.0;

        Widget BuildCheckbox(bool active = false, bool useOverlay = true) => new MaterialApp(
            home: new Material.Material(
                child: new CheckboxListTile(
                    value: active,
                    onChanged: _ => { },
                    fillColor: new WidgetStatePropertyAll<Color?>(fillColor),
                    overlayColor: useOverlay ? WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor) : null,
                    hoverColor: hoverColor,
                    splashRadius: splashRadius)));

        tester.PumpWidget(BuildCheckbox(useOverlay: false));
        TestGesture gesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(
                    color: fillColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha),
                    radius: splashRadius));

        tester.PumpWidget(BuildCheckbox(active: true, useOverlay: false));
        TestGesture gesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(
                    color: fillColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha),
                    radius: splashRadius));

        tester.PumpWidget(BuildCheckbox());
        TestGesture gesture3 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: inactivePressedOverlayColor, radius: splashRadius));

        tester.PumpWidget(BuildCheckbox(active: true));
        TestGesture gesture4 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: activePressedOverlayColor, radius: splashRadius));

        // Start hovering
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildCheckbox());
        tester.PumpAndSettle();

        TestGesture gesture5 = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture5.AddPointer();
        gesture5.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: hoverOverlayColor, radius: splashRadius));

        // Finish gestures to release resources.
        gesture1.Up();
        gesture2.Up();
        gesture3.Up();
        gesture4.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "CheckboxListTile respects splashRadius")]
    public void CheckboxListTileRespectsSplashRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        const double splashRadius = 30;
        Widget BuildApp() => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new CheckboxListTile(
                    value: false,
                    onChanged: newValue => { },
                    hoverColor: MaterialColors.Orange[500],
                    splashRadius: splashRadius)));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: MaterialColors.Orange[500], radius: splashRadius));
    }

    [Fact(DisplayName = "CheckboxListTile respects materialTapTargetSize")]
    public void CheckboxListTileRespectsMaterialTapTargetSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildWrap(child: new CheckboxListTile(value: true, onChanged: newValue => { })));

        // default test
        Assert.Equal(new Size(40.0, 40.0), tester.GetSize(Find.ByType<Checkbox>()));

        tester.PumpWidget(BuildWrap(
            child: new CheckboxListTile(
                materialTapTargetSize: MaterialTapTargetSize.Padded,
                value: true,
                onChanged: newValue => { })));

        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(Find.ByType<Checkbox>()));
    }

    [Fact(DisplayName = "Material3 - CheckboxListTile respects isError")]
    public void Material3CheckboxListTileRespectsIsError()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool? value = true;
        Widget BuildApp() => new MaterialApp(
            theme: themeData,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new CheckboxListTile(
                            isError: true,
                            value: value,
                            onChanged: newValue => setState(() => value = newValue))))));

        // Default color
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .RRect(color: themeData.ColorScheme.Error)
                .Path(color: themeData.ColorScheme.OnError));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle(color: themeData.ColorScheme.Error.WithOpacity(0.08))
                .RRect(color: themeData.ColorScheme.Error));
    }

    [Fact(DisplayName = "CheckboxListTile.adaptive shows the correct checkbox platform widget")]
    public void CheckboxListTileAdaptiveShowsTheCorrectCheckboxPlatformWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp(TargetPlatform platform) => new MaterialApp(
            theme: new ThemeData(platform: platform),
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) =>
                            CheckboxListTile.Adaptive(value: false, onChanged: newValue => { })))));

        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            tester.PumpWidget(BuildApp(platform));
            tester.PumpAndSettle();

            Finds.OneWidget(Find.ByType<CupertinoCheckbox>());
        }

        foreach (TargetPlatform platform in new TargetPlatform[]
        {
            TargetPlatform.Android,
            TargetPlatform.Fuchsia,
            TargetPlatform.Linux,
            TargetPlatform.Windows,
        })
        {
            tester.PumpWidget(BuildApp(platform));
            tester.PumpAndSettle();

            Finds.Nothing(Find.ByType<CupertinoCheckbox>());
        }
    }

    private FeedbackTester _feedback = new();

    [Fact(DisplayName = "feedback CheckboxListTile respects enableFeedback")]
    public void FeedbackCheckboxListTileRespectsEnableFeedback()
    {
        using FrameworkDartTester tester = CreateTester();
        void BuildTest(bool enableFeedback) => tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new CheckboxListTile(
                    value: false,
                    onChanged: value => { },
                    enableFeedback: enableFeedback))));

        BuildTest(false);
        tester.Tap(Find.ByType<CheckboxListTile>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);

        BuildTest(true);
        tester.Tap(Find.ByType<CheckboxListTile>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "CheckboxListTile has proper semantics")]
    public void CheckboxListTileHasProperSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        List<object?> log = [];
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(BuildWrap(
            child: new CheckboxListTile(
                value: true,
                onChanged: value => log.Add(value),
                title: new Text("Hello"),
                checkboxSemanticLabel: "there",
                internalAddSemanticForOnTap: true)));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<CheckboxListTile>()),
            MatchesSemantics(
                isButton: true,
                hasCheckedState: true,
                isChecked: true,
                hasEnabledState: true,
                isEnabled: true,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true,
                isFocusable: true,
                label: "Hello\nthere"));

        handle.Dispose();
    }

    [Fact(DisplayName = "CheckboxListTile.control widget should not request focus on traversal")]
    public void CheckboxListTileControlWidgetShouldNotRequestFocusOnTraversal()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey firstChildKey = new LabeledGlobalKey<State>(null);
        GlobalKey secondChildKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Column(
                    children: [
                        new CheckboxListTile(
                            value: true,
                            onChanged: value => { },
                            title: new Text("Hey", key: firstChildKey)),
                        new CheckboxListTile(
                            value: true,
                            onChanged: value => { },
                            title: new Text("There", key: secondChildKey)),
                    ]))));

        tester.Pump();
        Focus.Of(firstChildKey.CurrentContext!).RequestFocus();
        tester.Pump();
        Assert.True(Focus.Of(firstChildKey.CurrentContext!).HasPrimaryFocus);
        Focus.Of(firstChildKey.CurrentContext!).NextFocus();
        tester.Pump();
        Assert.False(Focus.Of(firstChildKey.CurrentContext!).HasPrimaryFocus);
        Assert.True(Focus.Of(secondChildKey.CurrentContext!).HasPrimaryFocus);
    }

    [Fact(DisplayName = "CheckboxListTile uses ListTileTheme controlAffinity")]
    public void CheckboxListTileUsesListTileThemeControlAffinity()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildListTile(ListTileControlAffinity controlAffinity) => new MaterialApp(
            home: new Material.Material(
                child: new ListTileTheme(
                    data: new ListTileThemeData(ControlAffinity: controlAffinity),
                    child: new CheckboxListTile(value: false, onChanged: value => { }))));

        tester.PumpWidget(BuildListTile(ListTileControlAffinity.Trailing));
        Finder trailing = Find.ByType<Checkbox>();
        Offset offsetTrailing = tester.GetTopLeft(trailing);
        Assert.Equal(new Offset(736.0, 8.0), offsetTrailing);

        tester.PumpWidget(BuildListTile(ListTileControlAffinity.Leading));
        Finder leading = Find.ByType<Checkbox>();
        Offset offsetLeading = tester.GetTopLeft(leading);
        Assert.Equal(new Offset(16.0, 8.0), offsetLeading);

        tester.PumpWidget(BuildListTile(ListTileControlAffinity.Platform));
        Finder platform = Find.ByType<Checkbox>();
        Offset offsetPlatform = tester.GetTopLeft(platform);
        Assert.Equal(new Offset(736.0, 8.0), offsetPlatform);
    }

    [Fact(DisplayName = "CheckboxListTile renders with default scale")]
    public void CheckboxListTileRendersWithDefaultScale()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(child: new CheckboxListTile(value: false, onChanged: null))));

        Finder transformFinder = Find.Ancestor(of: Find.ByType<Checkbox>(), matching: Find.ByType<Transform>());

        Finds.Nothing(transformFinder);
    }

    [Fact(DisplayName = "CheckboxListTile respects checkboxScaleFactor")]
    public void CheckboxListTileRespectsCheckboxScaleFactor()
    {
        using FrameworkDartTester tester = CreateTester();
        const double scale = 1.5;

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new CheckboxListTile(value: false, onChanged: null, checkboxScaleFactor: scale))));

        Transform widget = tester.Widget<Transform>(Find.Ancestor(
            of: Find.ByType<Checkbox>(),
            matching: Find.ByType<Transform>()));

        Assert.Equal(scale, widget.Matrix.GetMaxScaleOnAxis());
    }

    [Fact(DisplayName = "CheckboxListTile isThreeLine")]
    public void CheckboxListTileIsThreeLine()
    {
        using FrameworkDartTester tester = CreateTester();
        const double height = 300;
        const double switchTop = 130.0;

        Widget BuildFrame(
            bool? themeDataIsThreeLine = null,
            bool? themeIsThreeLine = null,
            bool? isThreeLine = null) => new MaterialApp(
            key: new UniqueKey(),
            theme: themeDataIsThreeLine != null
                ? new ThemeData(listTileTheme: new ListTileThemeData(IsThreeLine: themeDataIsThreeLine))
                : null,
            home: new Material.Material(
                child: new ListTileTheme(
                    data: themeIsThreeLine != null ? new ListTileThemeData(IsThreeLine: themeIsThreeLine) : null,
                    child: new ListView(
                        children: [
                            new CheckboxListTile(
                                isThreeLine: isThreeLine,
                                title: new Text("A"),
                                subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM"),
                                value: false,
                                onChanged: null),
                            new CheckboxListTile(
                                isThreeLine: isThreeLine,
                                title: new Text("A"),
                                subtitle: new Text("A"),
                                value: false,
                                onChanged: null),
                        ]))));

        void ExpectTwoLine()
        {
            Assert.Equal(
                Rect.FromLTWH(0.0, 0.0, 800.0, height),
                tester.GetRect(Find.ByType<CheckboxListTile>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 40.0 - 24.0, switchTop, 40.0, 40.0),
                tester.GetRect(Find.ByType<Checkbox>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 72.0),
                tester.GetRect(Find.ByType<CheckboxListTile>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 40.0 - 24.0, height + 16, 40.0, 40.0),
                tester.GetRect(Find.ByType<Checkbox>().At(1)));
        }

        void ExpectThreeLine()
        {
            Assert.Equal(
                Rect.FromLTWH(0.0, 0.0, 800.0, height),
                tester.GetRect(Find.ByType<CheckboxListTile>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 40.0 - 24.0, 8.0, 40.0, 40.0),
                tester.GetRect(Find.ByType<Checkbox>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 88.0),
                tester.GetRect(Find.ByType<CheckboxListTile>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 40.0 - 24.0, height + 8.0, 40.0, 40.0),
                tester.GetRect(Find.ByType<Checkbox>().At(1)));
        }

        tester.PumpWidget(BuildFrame());
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: false, themeIsThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true, themeIsThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(isThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeIsThreeLine: true, isThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true, isThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true, themeIsThreeLine: true, isThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeIsThreeLine: false, isThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: false, isThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: false, themeIsThreeLine: false, isThreeLine: true));
        ExpectThreeLine();
    }

    [Fact(DisplayName = "CheckboxListTile.adaptive isThreeLine")]
    public void CheckboxListTileAdaptiveIsThreeLine()
    {
        using FrameworkDartTester tester = CreateTester();
        const double height = 300;
        const double switchTop = 128.0;

        Widget BuildFrame(
            bool? themeDataIsThreeLine = null,
            bool? themeIsThreeLine = null,
            bool? isThreeLine = null) => new MaterialApp(
            key: new UniqueKey(),
            theme: new ThemeData(
                platform: TargetPlatform.IOS,
                listTileTheme: themeDataIsThreeLine != null
                    ? new ListTileThemeData(IsThreeLine: themeDataIsThreeLine)
                    : null),
            home: new Material.Material(
                child: new ListTileTheme(
                    data: themeIsThreeLine != null ? new ListTileThemeData(IsThreeLine: themeIsThreeLine) : null,
                    child: new ListView(
                        children: [
                            CheckboxListTile.Adaptive(
                                isThreeLine: isThreeLine,
                                title: new Text("A"),
                                subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM"),
                                value: false,
                                onChanged: null),
                            CheckboxListTile.Adaptive(
                                isThreeLine: isThreeLine,
                                title: new Text("A"),
                                subtitle: new Text("A"),
                                value: false,
                                onChanged: null),
                        ]))));

        void ExpectTwoLine()
        {
            Assert.Equal(
                Rect.FromLTWH(0.0, 0.0, 800.0, height),
                tester.GetRect(Find.ByType<CheckboxListTile>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 44.0 - 24.0, switchTop, 44.0, 44.0),
                tester.GetRect(Find.ByType<Checkbox>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 72.0),
                tester.GetRect(Find.ByType<CheckboxListTile>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 44.0 - 24.0, height + 14, 44.0, 44.0),
                tester.GetRect(Find.ByType<Checkbox>().At(1)));
        }

        void ExpectThreeLine()
        {
            Assert.Equal(
                Rect.FromLTWH(0.0, 0.0, 800.0, height),
                tester.GetRect(Find.ByType<CheckboxListTile>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 44.0 - 24.0, 8.0, 44.0, 44.0),
                tester.GetRect(Find.ByType<Checkbox>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 88.0),
                tester.GetRect(Find.ByType<CheckboxListTile>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 44.0 - 24.0, height + 8.0, 44.0, 44.0),
                tester.GetRect(Find.ByType<Checkbox>().At(1)));
        }

        tester.PumpWidget(BuildFrame());
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: false, themeIsThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true, themeIsThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(isThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeIsThreeLine: true, isThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true, isThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: true, themeIsThreeLine: true, isThreeLine: false));
        ExpectTwoLine();

        tester.PumpWidget(BuildFrame(themeIsThreeLine: false, isThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: false, isThreeLine: true));
        ExpectThreeLine();

        tester.PumpWidget(BuildFrame(themeDataIsThreeLine: false, themeIsThreeLine: false, isThreeLine: true));
        ExpectThreeLine();
    }

    [Fact(DisplayName = "titleAlignment position with title widget")]
    public void TitleAlignmentPositionWithTitleWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        var secondaryKey = new ValueKey<string>("secondary");
        const double titleHeight = 50.0;
        const double secondaryHeight = 24.0;
        // The default vertical padding for material 3 is 8.0.
        const double minVerticalPadding = 8.0;

        Widget BuildFrame(ListTileTitleAlignment? titleAlignment = null) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new CheckboxListTile(
                        titleAlignment: titleAlignment,
                        controlAffinity: ListTileControlAffinity.Leading,
                        value: true,
                        onChanged: newValue => { },
                        title: new SizedBox(width: 20.0, height: titleHeight),
                        secondary: new SizedBox(key: secondaryKey, width: 24.0, height: secondaryHeight)))));

        // If [ThemeData.useMaterial3] is true, the default title alignment is
        // [ListTileTitleAlignment.threeLine], which positions the leading and
        // trailing widgets center vertically in the tile if the [ListTile.isThreeLine]
        // property is false.
        tester.PumpWidget(BuildFrame());
        double checkboxHeight = tester.GetSize(Find.ByType<Checkbox>()).Height;
        double tileHeight = tester.GetSize(Find.ByType<ListTile>()).Height;
        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is ListTile tile && tile.TitleAlignment == null));
        Offset tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        Offset checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        Offset secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile.
        double centerPositionCheckbox = (tileHeight / 2) - (checkboxHeight / 2);
        double centerPositionSecondary = (tileHeight / 2) - (secondaryHeight / 2);
        Assert.Equal(centerPositionCheckbox, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.threeLine] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.ThreeLine));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.ThreeLine));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile,
        // If the [ListTile.isThreeLine] property is false.
        Assert.Equal(centerPositionCheckbox, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.titleHeight] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.TitleHeight));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.TitleHeight));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        Assert.Equal((tileHeight - checkboxHeight) / 2, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.top] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Top));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Top));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are placed minVerticalPadding below
        // the top of the title widget. The default for material 3 is 8.0.
        double topPosition = minVerticalPadding;
        Assert.Equal(topPosition, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(topPosition, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.center] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Center));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Center));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile.
        Assert.Equal(centerPositionCheckbox, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.bottom] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Bottom));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Bottom));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are placed minVerticalPadding above
        // the bottom of the subtitle widget.
        double bottomPositionCheckbox = tileHeight - minVerticalPadding - checkboxHeight;
        double bottomPositionSecondary = tileHeight - minVerticalPadding - secondaryHeight;
        Assert.Equal(bottomPositionCheckbox, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(bottomPositionSecondary, secondaryOffset.Dy - tileOffset.Dy);
    }

    [Fact(DisplayName = "titleAlignment position with title and subtitle widgets")]
    public void TitleAlignmentPositionWithTitleAndSubtitleWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        var secondaryKey = new ValueKey<string>("secondary");
        const double titleHeight = 50.0;
        const double subtitleHeight = 50.0;
        const double secondaryHeight = 24.0;
        const double verticalPadding = 8.0;

        Widget BuildFrame(ListTileTitleAlignment? titleAlignment = null) => new MaterialApp(
            home: new Material.Material(
                child: new Center(
                    child: new CheckboxListTile(
                        titleAlignment: titleAlignment,
                        controlAffinity: ListTileControlAffinity.Leading,
                        title: new SizedBox(width: 20.0, height: titleHeight),
                        subtitle: new SizedBox(width: 20.0, height: subtitleHeight),
                        secondary: new SizedBox(key: secondaryKey, width: 24.0, height: secondaryHeight),
                        value: true,
                        onChanged: newValue => { }))));

        // If [ThemeData.useMaterial3] is true, the default title alignment is
        // [ListTileTitleAlignment.threeLine], which positions the leading and
        // trailing widgets center vertically in the tile if the [ListTile.isThreeLine]
        // property is false.
        tester.PumpWidget(BuildFrame());
        double tileHeight = tester.GetSize(Find.ByType<ListTile>()).Height;
        double checkboxHeight = tester.GetSize(Find.ByType<Checkbox>()).Height;
        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is ListTile tile && tile.TitleAlignment == null));
        Offset tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        Offset checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        Offset secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile.
        double centerPositionOffsetCheckbox = (tileHeight / 2) - (checkboxHeight / 2);
        double centerPositionOffsetSecondary = (tileHeight / 2) - (secondaryHeight / 2);
        Assert.Equal(centerPositionOffsetCheckbox, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionOffsetSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.threeLine] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.ThreeLine));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.ThreeLine));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile,
        // If the [ListTile.isThreeLine] property is false.
        Assert.Equal(centerPositionOffsetCheckbox, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionOffsetSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.titleHeight] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.TitleHeight));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.TitleHeight));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are positioned 16.0 pixels below the
        // top of the title widget.
        const double titlePosition = 16.0;
        Assert.Equal(titlePosition, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(titlePosition, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.top] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Top));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Top));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are placed minVerticalPadding below
        // the top of the title widget.
        double topPosition = verticalPadding;
        Assert.Equal(topPosition, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(topPosition, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.center] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Center));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Center));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile.
        Assert.Equal(centerPositionOffsetCheckbox, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionOffsetSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.bottom] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Bottom));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Bottom));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        checkboxOffset = tester.GetTopLeft(Find.ByType<Checkbox>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are placed minVerticalPadding above
        // the bottom of the subtitle widget.
        double bottomPositionCheckbox = tileHeight - verticalPadding - checkboxHeight;
        double bottomPositionSecondary = tileHeight - verticalPadding - secondaryHeight;
        Assert.Equal(bottomPositionCheckbox, checkboxOffset.Dy - tileOffset.Dy);
        Assert.Equal(bottomPositionSecondary, secondaryOffset.Dy - tileOffset.Dy);
    }

    [Fact(DisplayName = "CheckboxListTile does not crash at zero area")]
    public void CheckboxListTileDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: SizedBox.Shrink(
                    child: new Scaffold(
                        body: BuildWrap(
                            child: new CheckboxListTile(
                                value: true,
                                onChanged: _ => { },
                                title: new Text("X"))))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CheckboxListTile>()));
    }

    [Fact(DisplayName = "CheckboxListTile horizontalTitleGap = 0.0")]
    public void CheckboxListTileHorizontalTitleGap00()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            TextDirection textDirection,
            double? themeHorizontalTitleGap = null,
            double? widgetHorizontalTitleGap = null) => new MaterialApp(
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new ListTileTheme(
                        data: new ListTileThemeData(HorizontalTitleGap: themeHorizontalTitleGap),
                        child: new Container(
                            alignment: Alignment.TopLeft,
                            child: new CheckboxListTile(
                                controlAffinity: ListTileControlAffinity.Leading,
                                horizontalTitleGap: widgetHorizontalTitleGap,
                                value: true,
                                title: new Text("title"),
                                onChanged: _ => { }))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(56.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(56.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeHorizontalTitleGap: 10, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(56.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(744.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(744.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeHorizontalTitleGap: 10, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(744.0, Right("title"));
    }

    [Fact(DisplayName = "CheckboxListTile horizontalTitleGap = (default) && ListTile minLeadingWidth = (default)")]
    public void CheckboxListTileHorizontalTitleGapDefaultListTileMinLeadingWidthDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection) => new MaterialApp(
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new CheckboxListTile(
                            controlAffinity: ListTileControlAffinity.Leading,
                            value: true,
                            title: new Text("title"),
                            onChanged: _ => { })))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // horizontalTitleGap: ListTileDefaultValue.horizontalTitleGap (16.0)
        Assert.Equal(72.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // horizontalTitleGap: ListTileDefaultValue.horizontalTitleGap (16.0)
        Assert.Equal(728.0, Right("title"));
    }

    [Fact(DisplayName = "CheckboxListTile horizontalTitleGap with visualDensity")]
    public void CheckboxListTileHorizontalTitleGapWithVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(double? horizontalTitleGap = null, VisualDensity? visualDensity = null) => new MaterialApp(
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new CheckboxListTile(
                            controlAffinity: ListTileControlAffinity.Leading,
                            visualDensity: visualDensity,
                            horizontalTitleGap: horizontalTitleGap,
                            value: true,
                            title: new Text("title"),
                            onChanged: _ => { })))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(
            horizontalTitleGap: 10.0,
            visualDensity: new VisualDensity(horizontal: VisualDensity.MinimumDensity)));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(58.0, Left("title"));

        // Pump another frame of the same widget to ensure the underlying render
        // object did not cache the original horizontalTitleGap calculation based on the
        // visualDensity
        tester.PumpWidget(BuildFrame(
            horizontalTitleGap: 10.0,
            visualDensity: new VisualDensity(horizontal: VisualDensity.MinimumDensity)));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(58.0, Left("title"));
    }

    [Fact(DisplayName = "CheckboxListTile minVerticalPadding = 80.0 Material 3")]
    public void CheckboxListTileMinVerticalPadding800Material3()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            TextDirection textDirection,
            double? themeMinVerticalPadding = null,
            double? widgetMinVerticalPadding = null) => new MaterialApp(
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new ListTileTheme(
                        data: new ListTileThemeData(MinVerticalPadding: themeMinVerticalPadding),
                        child: new Container(
                            alignment: Alignment.TopLeft,
                            child: new CheckboxListTile(
                                minVerticalPadding: widgetMinVerticalPadding,
                                value: true,
                                title: new Text("title"),
                                onChanged: _ => { }))))));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, widgetMinVerticalPadding: 80));
        // 80 + 80 + 24(Title) = 184
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinVerticalPadding: 0, widgetMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, widgetMinVerticalPadding: 80));
        // 80 + 80 + 24(Title) = 184
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinVerticalPadding: 0, widgetMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 184.0), tester.GetSize(Find.ByType<ListTile>()));
    }

    [Fact(DisplayName = "CheckboxListTile minVerticalPadding = 80.0 Material 2")]
    public void CheckboxListTileMinVerticalPadding800Material2()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            TextDirection textDirection,
            double? themeMinVerticalPadding = null,
            double? widgetMinVerticalPadding = null) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new ListTileTheme(
                        data: new ListTileThemeData(MinVerticalPadding: themeMinVerticalPadding),
                        child: new Container(
                            alignment: Alignment.TopLeft,
                            child: new CheckboxListTile(
                                minVerticalPadding: widgetMinVerticalPadding,
                                value: true,
                                title: new Text("title"),
                                onChanged: _ => { }))))));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, widgetMinVerticalPadding: 80));
        // 80 + 80 + 16(Title) = 176
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinVerticalPadding: 0, widgetMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, widgetMinVerticalPadding: 80));
        // 80 + 80 + 16(Title) = 176
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinVerticalPadding: 0, widgetMinVerticalPadding: 80));
        Assert.Equal(new Size(800.0, 176.0), tester.GetSize(Find.ByType<ListTile>()));
    }

    [Fact(DisplayName = "CheckboxListTile minLeadingWidth = 60.0")]
    public void CheckboxListTileMinLeadingWidth600()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            TextDirection textDirection,
            double? themeMinLeadingWidth = null,
            double? widgetMinLeadingWidth = null) => new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new ListTileTheme(
                        data: new ListTileThemeData(MinLeadingWidth: themeMinLeadingWidth),
                        child: new Container(
                            alignment: Alignment.TopLeft,
                            child: new CheckboxListTile(
                                controlAffinity: ListTileControlAffinity.Leading,
                                minLeadingWidth: widgetMinLeadingWidth,
                                value: true,
                                title: new Text("title"),
                                onChanged: _ => { }))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, widgetMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // 92.0 = 16.0(Default contentPadding) + 16.0(Default horizontalTitleGap) + 60.0
        Assert.Equal(92.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(92.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeMinLeadingWidth: 0, widgetMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(92.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, widgetMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // 708.0 = 800.0 - (16.0(Default contentPadding) + 16.0(Default horizontalTitleGap) + 60.0)
        Assert.Equal(708.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(708.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeMinLeadingWidth: 0, widgetMinLeadingWidth: 60));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(708.0, Right("title"));
    }

    [Fact(DisplayName = "CheckboxListTile minTileHeight")]
    public void CheckboxListTileMinTileHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection, double? minTileHeight = null) => new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new CheckboxListTile(
                            value: true,
                            minTileHeight: minTileHeight,
                            onChanged: _ => { })))));

        // Default list tile with height = 56.0
        tester.PumpWidget(BuildFrame(TextDirection.Ltr));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));

        // Set list tile height = 30.0
        tester.PumpWidget(BuildFrame(TextDirection.Ltr, minTileHeight: 30));
        Assert.Equal(new Size(800.0, 30.0), tester.GetSize(Find.ByType<ListTile>()));

        // Set list tile height = 60.0
        tester.PumpWidget(BuildFrame(TextDirection.Ltr, minTileHeight: 60));
        Assert.Equal(new Size(800.0, 60.0), tester.GetSize(Find.ByType<ListTile>()));
    }

    private sealed class SelectedGrabMouseCursor : WidgetStateMouseCursor
    {
        public SelectedGrabMouseCursor()
            : base("_SelectedGrabMouseCursor()")
        {
        }

        public override MouseCursor Resolve(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Selected))
            {
                return SystemMouseCursors.Grab;
            }

            return SystemMouseCursors.Basic;
        }
    }
}
