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

// Dart parity source: material_ui/test/switch_list_tile_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SwitchListTileUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Widget BuildWrap(Widget child) => new MediaQuery(
        data: new MediaQueryData(),
        child: new Directionality(textDirection: TextDirection.Ltr, child: new Material.Material(child: child)));

    [Fact(DisplayName = "SwitchListTile control test")]
    public void SwitchListTileControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        List<object?> log = [];
        tester.PumpWidget(BuildWrap(
            child: new SwitchListTile(value: true, onChanged: value => log.Add(value), title: new Text("Hello"))));
        tester.Tap(Find.Text("Hello"));
        log.Add("-");
        tester.Tap(Find.ByType<Switch>());
        Assert.Equal(new object?[] { false, "-", false }, log);
    }

    [Fact(DisplayName = "SwitchListTile semantics test")]
    public void SwitchListTileSemanticsTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(BuildWrap(
            child: new Column(
                children: [
                    new SwitchListTile(
                        value: true,
                        onChanged: value => { },
                        title: new Text("AAA"),
                        secondary: new Text("aaa"),
                        internalAddSemanticForOnTap: true),
                    new CheckboxListTile(
                        value: true,
                        onChanged: value => { },
                        title: new Text("BBB"),
                        secondary: new Text("bbb"),
                        internalAddSemanticForOnTap: true),
                    new RadioListTile<bool>(
                        value: true,
                        groupValue: false,
                        onChanged: value => { },
                        title: new Text("CCC"),
                        secondary: new Text("ccc"),
                        internalAddSemanticForOnTap: true),
                ])));

        // This test verifies that the label and the control get merged.
        semantics.ExpectHasSemantics(TestSemantics.Root(
            children: [
                TestSemantics.RootChild(
                    id: 1,
                    rect: Rect.FromLTWH(0.0, 0.0, 800.0, 56.0),
                    flags: SemanticsFlags.IsButton | SemanticsFlags.HasEnabledState | SemanticsFlags.HasToggledState
                        | SemanticsFlags.IsEnabled
                        | SemanticsFlags.IsFocusable
                        | SemanticsFlags.IsToggled
                        | SemanticsFlags.HasSelectedState,
                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                    label: "aaa\nAAA"),
                TestSemantics.RootChild(
                    id: 3,
                    rect: Rect.FromLTWH(0.0, 0.0, 800.0, 56.0),
                    transform: Matrix4.TranslationValues(0.0, 56.0, 0.0),
                    flags: SemanticsFlags.IsButton | SemanticsFlags.HasCheckedState | SemanticsFlags.HasEnabledState
                        | SemanticsFlags.IsChecked
                        | SemanticsFlags.IsEnabled
                        | SemanticsFlags.IsFocusable
                        | SemanticsFlags.HasSelectedState,
                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                    label: "bbb\nBBB"),
                TestSemantics.RootChild(
                    id: 5,
                    rect: Rect.FromLTWH(0.0, 0.0, 800.0, 56.0),
                    transform: Matrix4.TranslationValues(0.0, 112.0, 0.0),
                    flags: SemanticsFlags.IsButton | SemanticsFlags.HasCheckedState | SemanticsFlags.HasEnabledState
                        | SemanticsFlags.IsEnabled
                        | SemanticsFlags.IsFocusable
                        | SemanticsFlags.IsInMutuallyExclusiveGroup
                        | SemanticsFlags.HasSelectedState,
                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                    label: "CCC\nccc"),
            ]));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Material2 - SwitchListTile has the right colors")]
    public void Material2SwitchListTileHasTheRightColors()
    {
        using FrameworkDartTester tester = CreateTester();
        bool value = false;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.All(8.0)),
            child: new Theme(
                data: new ThemeData(useMaterial3: false),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Material.Material(
                            child: new SwitchListTile(
                                value: value,
                                onChanged: newValue => setState(() => value = newValue),
                                activeColor: MaterialColors.Red[500],
                                activeTrackColor: MaterialColors.Green[500],
                                inactiveThumbColor: MaterialColors.Yellow[500],
                                inactiveTrackColor: MaterialColors.Blue[500])))))));

        PaintAssert.Paints(
            Find.ByType<Switch>(),
            PaintPattern.Paints
                .RRect(color: MaterialColors.Blue[500])
                .RRect()
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: MaterialColors.Yellow[500]));

        tester.Tap(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(color: MaterialColors.Green[500])
                .RRect()
                .RRect(color: new Color(0x33000000))
                .RRect(color: new Color(0x24000000))
                .RRect(color: new Color(0x1f000000))
                .RRect(color: MaterialColors.Red[500]));
    }

    [Fact(DisplayName = "Material3 - SwitchListTile has the right colors")]
    public void Material3SwitchListTileHasTheRightColors()
    {
        using FrameworkDartTester tester = CreateTester();
        bool value = false;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Padding: EdgeInsets.All(8.0)),
            child: new Theme(
                data: new ThemeData(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Material.Material(
                            child: new SwitchListTile(
                                value: value,
                                onChanged: newValue => setState(() => value = newValue),
                                activeColor: MaterialColors.Red[500],
                                activeTrackColor: MaterialColors.Green[500],
                                inactiveThumbColor: MaterialColors.Yellow[500],
                                inactiveTrackColor: MaterialColors.Blue[500])))))));

        PaintAssert.Paints(
            Find.ByType<Switch>(),
            PaintPattern.Paints
                .RRect(color: MaterialColors.Blue[500])
                .RRect()
                .RRect(color: MaterialColors.Yellow[500]));

        tester.Tap(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(color: MaterialColors.Green[500])
                .RRect()
                .RRect(color: MaterialColors.Red[500]));
    }

    [Fact(DisplayName = "SwitchListTile.adaptive only uses material switch")]
    public void SwitchListTileAdaptiveOnlyUsesMaterialSwitch()
    {
        using FrameworkDartTester tester = CreateTester();
        bool value = false;

        Widget BuildFrame(TargetPlatform platform) => new MaterialApp(
            theme: new ThemeData(platform: platform),
            home: new StatefulBuilder(
                builder: (context, setState) => new Material.Material(
                    child: new Center(
                        child: SwitchListTile.Adaptive(
                            value: value,
                            onChanged: newValue => setState(() => value = newValue))))));

        foreach (TargetPlatform platform in new TargetPlatform[]
        {
            TargetPlatform.IOS,
            TargetPlatform.MacOS,
            TargetPlatform.Android,
            TargetPlatform.Fuchsia,
            TargetPlatform.Linux,
            TargetPlatform.Windows,
        })
        {
            value = false;
            tester.PumpWidget(BuildFrame(platform));
            Finds.Nothing(Find.ByType<CupertinoSwitch>());
            Finds.OneWidget(Find.ByType<Switch>());
            Assert.False(value);

            tester.Tap(Find.ByType<SwitchListTile>());
            Assert.True(value);
        }
    }

    [Fact(DisplayName = "SwitchListTile contentPadding")]
    public void SwitchListTileContentPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection) => new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new SwitchListTile(
                            contentPadding: EdgeInsetsDirectional.Only(
                                start: 10.0,
                                end: 20.0,
                                top: 30.0,
                                bottom: 40.0),
                            secondary: new Text("L"),
                            title: new Text("title"),
                            value: true,
                            onChanged: selected => { })))));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));

        Assert.Equal(10.0, tester.GetTopLeft(Find.Text("L")).Dx); // contentPadding.start = 10
        Assert.Equal(780.0, tester.GetTopRight(Find.ByType<Switch>()).Dx); // 800 - contentPadding.end

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));

        Assert.Equal(20.0, tester.GetTopLeft(Find.ByType<Switch>()).Dx); // contentPadding.end = 20
        Assert.Equal(790.0, tester.GetTopRight(Find.Text("L")).Dx); // 800 - contentPadding.start
    }

    [Fact(DisplayName = "SwitchListTile forwards statesController to ListTile")]
    public void SwitchListTileForwardsStatesControllerToListTile()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new WidgetStatesController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new SwitchListTile(
                            value: true,
                            onChanged: _ => { },
                            title: new Text("Switch"),
                            statesController: controller),
                    ]))));

        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>());

        Assert.Same(controller, listTile.StatesController);
    }

    [Fact(DisplayName = "SwitchListTile can autofocus unless disabled.")]
    public void SwitchListTileCanAutofocusUnlessDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey childKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new SwitchListTile(
                            value: true,
                            onChanged: _ => { },
                            title: new Text("A", key: childKey),
                            autofocus: true),
                    ]))));

        tester.Pump();
        Assert.True(Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new ListView(
                    children: [
                        new SwitchListTile(
                            value: true,
                            onChanged: null,
                            title: new Text("A", key: childKey),
                            autofocus: true),
                    ]))));

        tester.Pump();
        Assert.False(Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);
    }

    [Fact(DisplayName = "SwitchListTile controlAffinity test")]
    public void SwitchListTileControlAffinityTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new SwitchListTile(
                    value: true,
                    onChanged: null,
                    secondary: new Icon(Icons.Info),
                    title: new Text("Title"),
                    controlAffinity: ListTileControlAffinity.Leading))));

        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>());
        // When controlAffinity is ListTileControlAffinity.leading, the position of
        // Switch is at leading edge and SwitchListTile.secondary at trailing edge.
        // Find the ExcludeFocus widget within the ListTile's leading
        ExcludeFocus excludeFocusWidget = tester.Widget<ExcludeFocus>(Find.ByWidgetPredicate(
            widget => listTile.Leading == widget && widget is ExcludeFocus));

        // Assert that the ExcludeFocus widget is not null
        Assert.NotNull(excludeFocusWidget);

        // Assert that the child of ExcludeFocus is Switch
        Assert.IsType<Switch>(excludeFocusWidget.Child);

        // Assert that the trailing is Icon
        Assert.IsType<Icon>(listTile.Trailing);
    }

    [Fact(DisplayName = "SwitchListTile controlAffinity default value test")]
    public void SwitchListTileControlAffinityDefaultValueTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new SwitchListTile(
                    value: true,
                    onChanged: null,
                    secondary: new Icon(Icons.Info),
                    title: new Text("Title")))));

        ListTile listTile = tester.Widget<ListTile>(Find.ByType<ListTile>());
        // By default, value of controlAffinity is ListTileControlAffinity.platform,
        // where the position of SwitchListTile.secondary is at leading edge and Switch
        // at trailing edge. This also covers test for ListTileControlAffinity.trailing.
        // Find the ExcludeFocus widget within the ListTile's trailing
        ExcludeFocus excludeFocusWidget = tester.Widget<ExcludeFocus>(Find.ByWidgetPredicate(
            widget => listTile.Trailing == widget && widget is ExcludeFocus));

        // Assert that the ExcludeFocus widget is not null
        Assert.NotNull(excludeFocusWidget);

        // Assert that the child of ExcludeFocus is Switch
        Assert.IsType<Switch>(excludeFocusWidget.Child);

        // Assert that the leading is Icon
        Assert.IsType<Icon>(listTile.Leading);
    }

    [Fact(DisplayName = "SwitchListTile respects shape")]
    public void SwitchListTileRespectsShape()
    {
        using FrameworkDartTester tester = CreateTester();
        ShapeBorder shapeBorder = new RoundedRectangleBorder(
            borderRadius: BorderRadius.Horizontal(right: Radius.Circular(100)));

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new SwitchListTile(
                    value: true,
                    onChanged: null,
                    title: new Text("Title"),
                    shape: shapeBorder))));

        Assert.Equal(shapeBorder, tester.Widget<InkWell>(Find.ByType<InkWell>()).CustomBorder);
    }

    [Fact(DisplayName = "SwitchListTile respects tileColor")]
    public void SwitchListTileRespectsTileColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color tileColor = MaterialColors.Red.Shade500;

        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new SwitchListTile(
                    value: false,
                    onChanged: null,
                    title: new Text("Title"),
                    tileColor: tileColor))));

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: tileColor));
    }

    [Fact(DisplayName = "SwitchListTile respects selectedTileColor")]
    public void SwitchListTileRespectsSelectedTileColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color selectedTileColor = MaterialColors.Green.Shade500;

        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new SwitchListTile(
                    value: false,
                    onChanged: null,
                    title: new Text("Title"),
                    selected: true,
                    selectedTileColor: selectedTileColor))));

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: selectedTileColor));
    }

    [Fact(DisplayName = "SwitchListTile selected item text Color")]
    public void SwitchListTileSelectedItemTextColor()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/pull/76909
        var activeColor = new Color(0xff00ff00);

        Widget BuildFrame(Color? activeColor = null, Color? thumbColor = null) => new MaterialApp(
            theme: new ThemeData(
                switchTheme: new SwitchThemeData(
                    ThumbColor: WidgetStateProperty<Color?>.ResolveWith(
                        states => states.Contains(WidgetState.Selected) ? thumbColor : null))),
            home: new Scaffold(
                body: new Center(
                    child: new SwitchListTile(
                        activeColor: activeColor,
                        selected: true,
                        title: new Text("title"),
                        value: true,
                        onChanged: value => { }))));

        Color? TextColor(string text) => tester.RenderObject<RenderParagraph>(Find.Text(text)).Text.Style?.Color;

        tester.PumpWidget(BuildFrame(activeColor: activeColor));
        Assert.Equal(activeColor, TextColor("title"));

        tester.PumpWidget(BuildFrame(activeColor: activeColor));
        Assert.Equal(activeColor, TextColor("title"));
    }

    [Fact(DisplayName = "SwitchListTile respects visualDensity")]
    public void SwitchListTileRespectsVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        void BuildTest(VisualDensity visualDensity) => tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new SwitchListTile(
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

    [Fact(DisplayName = "SwitchListTile respects focusNode")]
    public void SwitchListTileRespectsFocusNode()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey childKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new SwitchListTile(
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

    [Fact(DisplayName = "SwitchListTile onFocusChange callback")]
    public void SwitchListTileOnFocusChangeCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        var node = new FocusNode(debugLabel: "SwitchListTile onFocusChange");
        bool gotFocus = false;
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new SwitchListTile(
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

    [Fact(DisplayName = "SwitchListTile.adaptive onFocusChange Callback")]
    public void SwitchListTileAdaptiveOnFocusChangeCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        var node = new FocusNode(debugLabel: "SwitchListTile.adaptive onFocusChange");
        bool gotFocus = false;
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: SwitchListTile.Adaptive(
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

    private FeedbackTester _feedback = new();

    [Fact(DisplayName = "feedback SwitchListTile respects enableFeedback")]
    public void FeedbackSwitchListTileRespectsEnableFeedback()
    {
        using FrameworkDartTester tester = CreateTester();
        void BuildTest(bool enableFeedback) => tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new SwitchListTile(value: false, onChanged: value => { }, enableFeedback: enableFeedback))));

        BuildTest(false);
        tester.Tap(Find.ByType<SwitchListTile>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);

        BuildTest(true);
        tester.Tap(Find.ByType<SwitchListTile>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "SwitchListTile respects hoverColor")]
    public void SwitchListTileRespectsHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new StatefulBuilder(
                    builder: (context, setState) => new SizedBox(
                        width: 500,
                        height: 100,
                        child: new Material.Material(
                            color: MaterialColors.White,
                            child: new SwitchListTile(
                                value: false,
                                key: key,
                                hoverColor: MaterialColors.Orange[500],
                                title: new Text("A"),
                                onChanged: value => { })))))));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByKey(key)));

        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(key))),
            PaintPattern.Paints
                .Rect()
                .Rect(color: MaterialColors.Orange[500], rect: Rect.FromLTRB(0.0, 0.0, 500.0, 100.0)));
    }

    [Fact(DisplayName = "Material2 - SwitchListTile respects thumbColor in active/enabled states")]
    public void Material2SwitchListTileRespectsThumbColorInActiveEnabledStates()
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

        Widget BuildSwitchListTile(bool enabled, bool selected) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => new SwitchListTile(
                        value: selected,
                        thumbColor: thumbColor,
                        onChanged: enabled ? _ => { } : null))));

        tester.PumpWidget(BuildSwitchListTile(enabled: false, selected: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect().RRect().RRect().RRect(color: inactiveDisabledThumbColor));

        tester.PumpWidget(BuildSwitchListTile(enabled: false, selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect().RRect().RRect().RRect(color: activeDisabledThumbColor));

        tester.PumpWidget(BuildSwitchListTile(enabled: true, selected: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect().RRect().RRect().RRect(color: inactiveEnabledThumbColor));

        tester.PumpWidget(BuildSwitchListTile(enabled: true, selected: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect().RRect().RRect().RRect(color: activeEnabledThumbColor));
    }

    [Fact(DisplayName = "Material3 - SwitchListTile respects thumbColor in active/enabled states")]
    public void Material3SwitchListTileRespectsThumbColorInActiveEnabledStates()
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

        Widget BuildSwitchListTile(bool enabled, bool selected) => new MaterialApp(
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => new SwitchListTile(
                        value: selected,
                        thumbColor: thumbColor,
                        onChanged: enabled ? _ => { } : null))));

        tester.PumpWidget(BuildSwitchListTile(enabled: false, selected: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect(color: inactiveDisabledThumbColor));

        tester.PumpWidget(BuildSwitchListTile(enabled: false, selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect(color: activeDisabledThumbColor));

        tester.PumpWidget(BuildSwitchListTile(enabled: true, selected: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect(color: inactiveEnabledThumbColor));

        tester.PumpWidget(BuildSwitchListTile(enabled: true, selected: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect(color: activeEnabledThumbColor));
    }

    [Fact(DisplayName = "Material2 - SwitchListTile respects thumbColor in hovered/pressed states")]
    public void Material2SwitchListTileRespectsThumbColorInHoveredPressedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredThumbColor = new Color(0xFF4caf50);
        var pressedThumbColor = new Color(0xFFF44336);

        Color GetThumbColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return pressedThumbColor;
            }

            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredThumbColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor thumbColor = WidgetStateColor.ResolveWith(GetThumbColor);

        Widget BuildSwitchListTile() => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) =>
                        new SwitchListTile(value: false, thumbColor: thumbColor, onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitchListTile());
        tester.PumpAndSettle();

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));

        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect().RRect().RRect().RRect(color: hoveredThumbColor));

        // On pressed state
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect().RRect().RRect().RRect(color: pressedThumbColor));
    }

    [Fact(DisplayName = "Material3 - SwitchListTile respects thumbColor in hovered/pressed states")]
    public void Material3SwitchListTileRespectsThumbColorInHoveredPressedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredThumbColor = new Color(0xFF4caf50);
        var pressedThumbColor = new Color(0xFFF44336);

        Color GetThumbColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return pressedThumbColor;
            }

            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredThumbColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor thumbColor = WidgetStateColor.ResolveWith(GetThumbColor);

        Widget BuildSwitchListTile() => new MaterialApp(
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) =>
                        new SwitchListTile(value: false, thumbColor: thumbColor, onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitchListTile());
        tester.PumpAndSettle();

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));

        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect(color: hoveredThumbColor));

        // On pressed state
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect(color: pressedThumbColor));
    }

    [Fact(DisplayName = "SwitchListTile respects trackColor in active/enabled states")]
    public void SwitchListTileRespectsTrackColorInActiveEnabledStates()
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

        Widget BuildSwitchListTile(bool enabled, bool selected) => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new SwitchListTile(
                    value: selected,
                    trackColor: trackColor,
                    onChanged: enabled ? _ => { } : null)));

        tester.PumpWidget(BuildSwitchListTile(enabled: false, selected: false));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(color: inactiveDisabledTrackColor));

        tester.PumpWidget(BuildSwitchListTile(enabled: false, selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(color: activeDisabledTrackColor));

        tester.PumpWidget(BuildSwitchListTile(enabled: true, selected: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(color: inactiveEnabledTrackColor));

        tester.PumpWidget(BuildSwitchListTile(enabled: true, selected: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(color: activeEnabledTrackColor));
    }

    [Fact(DisplayName = "SwitchListTile respects trackColor in hovered states")]
    public void SwitchListTileRespectsTrackColorInHoveredStates()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredTrackColor = new Color(0xFF4caf50);

        Color GetTrackColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredTrackColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor trackColor = WidgetStateColor.ResolveWith(GetTrackColor);

        Widget BuildSwitchListTile() => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) =>
                    new SwitchListTile(value: false, trackColor: trackColor, onChanged: _ => { })));

        tester.PumpWidget(BuildSwitchListTile());
        tester.PumpAndSettle();

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));

        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect(color: hoveredTrackColor));
    }

    [Fact(DisplayName = "SwitchListTile respects thumbIcon - M3")]
    public void SwitchListTileRespectsThumbIconM3()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeIcon = new Icon(Icons.Check);
        var inactiveIcon = new Icon(Icons.Close);

        WidgetStateProperty<Icon?> ThumbIcon(Icon? activeIcon, Icon? inactiveIcon) =>
            WidgetStateProperty<Icon?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Selected))
            {
                return activeIcon;
            }

            return inactiveIcon;
        });

        Widget BuildSwitchListTile(bool enabled, bool active, Icon? activeIcon = null, Icon? inactiveIcon = null) =>
            new MaterialApp(
            home: BuildWrap(
                child: new StatefulBuilder(
                    builder: (context, setState) => new SwitchListTile(
                        thumbIcon: ThumbIcon(activeIcon, inactiveIcon),
                        value: active,
                        onChanged: enabled ? _ => { } : null))));

        // active icon shows when switch is on.
        tester.PumpWidget(BuildSwitchListTile(enabled: true, active: true, activeIcon: activeIcon));
        tester.PumpAndSettle();
        Switch switchWidget0 = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(
            activeIcon,
            switchWidget0.ThumbIcon?.Resolve(new HashSet<WidgetState> { WidgetState.Selected }));
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().Paragraph(offset: new Offset(32.0, 12.0)));

        // inactive icon shows when switch is off.
        tester.PumpWidget(BuildSwitchListTile(enabled: true, active: false, inactiveIcon: inactiveIcon));
        tester.PumpAndSettle();
        Switch switchWidget1 = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(inactiveIcon, switchWidget1.ThumbIcon?.Resolve(new HashSet<WidgetState>()));
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect().Paragraph(offset: new Offset(12.0, 12.0)));

        // active icon doesn't show when switch is off.
        tester.PumpWidget(BuildSwitchListTile(enabled: true, active: false, activeIcon: activeIcon));
        tester.PumpAndSettle();
        Switch switchWidget2 = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(
            activeIcon,
            switchWidget2.ThumbIcon?.Resolve(new HashSet<WidgetState> { WidgetState.Selected }));
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect());

        // inactive icon doesn't show when switch is on.
        tester.PumpWidget(BuildSwitchListTile(enabled: true, active: true, inactiveIcon: inactiveIcon));
        tester.PumpAndSettle();
        Switch switchWidget3 = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(inactiveIcon, switchWidget3.ThumbIcon?.Resolve(new HashSet<WidgetState>()));
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().Restore());

        // without icon
        tester.PumpWidget(BuildSwitchListTile(enabled: true, active: false));
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect().RRect().Restore());
    }

    [Fact(DisplayName = "Material2 - SwitchListTile respects materialTapTargetSize")]
    public void Material2SwitchListTileRespectsMaterialTapTargetSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSwitchListTile(MaterialTapTargetSize materialTapTargetSize) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => new SwitchListTile(
                        materialTapTargetSize: materialTapTargetSize,
                        value: false,
                        onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitchListTile(MaterialTapTargetSize.Padded));
        Switch switchWidget = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(MaterialTapTargetSize.Padded, switchWidget.MaterialTapTargetSize);
        Assert.Equal(new Size(59.0, 48.0), tester.GetSize(Find.ByType<Switch>()));

        tester.PumpWidget(BuildSwitchListTile(MaterialTapTargetSize.ShrinkWrap));
        Switch switchWidget1 = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(MaterialTapTargetSize.ShrinkWrap, switchWidget1.MaterialTapTargetSize);
        Assert.Equal(new Size(59.0, 40.0), tester.GetSize(Find.ByType<Switch>()));
    }

    [Fact(DisplayName = "Material3 - SwitchListTile respects materialTapTargetSize")]
    public void Material3SwitchListTileRespectsMaterialTapTargetSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSwitchListTile(MaterialTapTargetSize materialTapTargetSize) => new MaterialApp(
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => new SwitchListTile(
                        materialTapTargetSize: materialTapTargetSize,
                        value: false,
                        onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitchListTile(MaterialTapTargetSize.Padded));
        Switch switchWidget = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(MaterialTapTargetSize.Padded, switchWidget.MaterialTapTargetSize);
        Assert.Equal(new Size(60.0, 48.0), tester.GetSize(Find.ByType<Switch>()));

        tester.PumpWidget(BuildSwitchListTile(MaterialTapTargetSize.ShrinkWrap));
        Switch switchWidget1 = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(MaterialTapTargetSize.ShrinkWrap, switchWidget1.MaterialTapTargetSize);
        Assert.Equal(new Size(60.0, 40.0), tester.GetSize(Find.ByType<Switch>()));
    }

    [Fact(DisplayName = "Material2 - SwitchListTile.adaptive respects applyCupertinoTheme")]
    public void Material2SwitchListTileAdaptiveRespectsApplyCupertinoTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSwitchListTile(bool applyCupertinoTheme, TargetPlatform platform) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false, platform: platform),
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => SwitchListTile.Adaptive(
                        applyCupertinoTheme: applyCupertinoTheme,
                        value: true,
                        onChanged: _ => { }))));

        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            tester.PumpWidget(BuildSwitchListTile(true, platform));
            tester.PumpAndSettle();
            Finds.OneWidget(Find.ByType<Switch>());
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints.RRect(color: new Color(0xFF2196F3)));

            tester.PumpWidget(BuildSwitchListTile(false, platform));
            tester.PumpAndSettle();
            Finds.OneWidget(Find.ByType<Switch>());
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints.RRect(color: new Color(0xFF34C759)));
        }
    }

    [Fact(DisplayName = "Material3 - SwitchListTile.adaptive respects applyCupertinoTheme")]
    public void Material3SwitchListTileAdaptiveRespectsApplyCupertinoTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSwitchListTile(bool applyCupertinoTheme, TargetPlatform platform) => new MaterialApp(
            theme: new ThemeData(platform: platform),
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => SwitchListTile.Adaptive(
                        applyCupertinoTheme: applyCupertinoTheme,
                        value: true,
                        onChanged: _ => { }))));

        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            tester.PumpWidget(BuildSwitchListTile(true, platform));
            tester.PumpAndSettle();
            Finds.OneWidget(Find.ByType<Switch>());
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints.RRect(color: new Color(0xFF6750A4)));

            tester.PumpWidget(BuildSwitchListTile(false, platform));
            tester.PumpAndSettle();
            Finds.OneWidget(Find.ByType<Switch>());
            PaintAssert.Paints(
                (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
                PaintPattern.Paints.RRect(color: new Color(0xFF34C759)));
        }
    }

    [Fact(DisplayName = "Material2 - SwitchListTile respects materialTapTargetSize")]
    public void Material2SwitchListTileRespectsMaterialTapTargetSize2()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSwitchListTile(MaterialTapTargetSize materialTapTargetSize) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => new SwitchListTile(
                        materialTapTargetSize: materialTapTargetSize,
                        value: false,
                        onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitchListTile(MaterialTapTargetSize.Padded));
        Switch switchWidget = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(MaterialTapTargetSize.Padded, switchWidget.MaterialTapTargetSize);
        Assert.Equal(new Size(59.0, 48.0), tester.GetSize(Find.ByType<Switch>()));

        tester.PumpWidget(BuildSwitchListTile(MaterialTapTargetSize.ShrinkWrap));
        Switch switchWidget1 = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(MaterialTapTargetSize.ShrinkWrap, switchWidget1.MaterialTapTargetSize);
        Assert.Equal(new Size(59.0, 40.0), tester.GetSize(Find.ByType<Switch>()));
    }

    [Fact(DisplayName = "Material3 - SwitchListTile respects materialTapTargetSize")]
    public void Material3SwitchListTileRespectsMaterialTapTargetSize2()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSwitchListTile(MaterialTapTargetSize materialTapTargetSize) => new MaterialApp(
            home: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => new SwitchListTile(
                        materialTapTargetSize: materialTapTargetSize,
                        value: false,
                        onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitchListTile(MaterialTapTargetSize.Padded));
        Switch switchWidget = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(MaterialTapTargetSize.Padded, switchWidget.MaterialTapTargetSize);
        Assert.Equal(new Size(60.0, 48.0), tester.GetSize(Find.ByType<Switch>()));

        tester.PumpWidget(BuildSwitchListTile(MaterialTapTargetSize.ShrinkWrap));
        Switch switchWidget1 = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(MaterialTapTargetSize.ShrinkWrap, switchWidget1.MaterialTapTargetSize);
        Assert.Equal(new Size(60.0, 40.0), tester.GetSize(Find.ByType<Switch>()));
    }

    [Fact(DisplayName = "SwitchListTile passes the value of dragStartBehavior to Switch")]
    public void SwitchListTilePassesTheValueOfDragStartBehaviorToSwitch()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildSwitchListTile(DragStartBehavior dragStartBehavior) => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) =>
                    new SwitchListTile(dragStartBehavior: dragStartBehavior, value: false, onChanged: _ => { })));

        tester.PumpWidget(BuildSwitchListTile(DragStartBehavior.Start));
        Switch switchWidget = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(DragStartBehavior.Start, switchWidget.DragStartBehavior);

        tester.PumpWidget(BuildSwitchListTile(DragStartBehavior.Down));
        Switch switchWidget1 = tester.Widget<Switch>(Find.ByType<Switch>());
        Assert.Equal(DragStartBehavior.Down, switchWidget1.DragStartBehavior);
    }

    [DebugOnlyFact(DisplayName = "Switch on SwitchListTile changes mouse cursor when hovered")]
    public void SwitchOnSwitchListTileChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test SwitchListTile.adaptive() constructor
        tester.PumpWidget(BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => SwitchListTile.Adaptive(
                    mouseCursor: SystemMouseCursors.Text,
                    value: false,
                    onChanged: _ => { }))));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<Switch>()));

        tester.Pump();

        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));

        // Test SwitchListTile() constructor
        tester.PumpWidget(BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new SwitchListTile(
                    mouseCursor: SystemMouseCursors.Forbidden,
                    value: false,
                    onChanged: _ => { }))));

        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
        Assert.Equal(
            SystemMouseCursors.Forbidden,
            ActiveCursor(gesture));

        // Test default cursor
        tester.PumpWidget(BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new SwitchListTile(value: false, onChanged: _ => { }))));

        Assert.Equal(SystemMouseCursors.Click, ActiveCursor(gesture));

        // Test default cursor when disabled
        tester.PumpWidget(BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new SwitchListTile(value: false, onChanged: null))));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
    }

    [Fact(DisplayName = "Switch with splash radius set")]
    public void SwitchWithSplashRadiusSet()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        const double splashRadius = 35;
        tester.PumpWidget(BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) =>
                    new SwitchListTile(splashRadius: splashRadius, value: false, onChanged: _ => { }))));

        tester.PumpAndSettle();

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));

        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.Circle(radius: splashRadius));
    }

    [Fact(DisplayName = "The overlay color for the thumb of the switch resolves in active/pressed/hovered states")]
    public void TheOverlayColorForTheThumbOfTheSwitchResolvesInActivePressedHoveredStates()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var activeThumbColor = new Color(0xFF000000);
        var inactiveThumbColor = new Color(0xFF000010);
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

        Widget BuildSwitch(bool active = false, bool focused = false, bool useOverlay = true) => new MaterialApp(
            home: new Scaffold(
                body: new SwitchListTile(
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
                    hoverColor: hoverColor)));

        // test inactive Switch, and overlayColor is set to null.
        tester.PumpWidget(BuildSwitch(useOverlay: false));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect()
                .Circle(color: inactiveThumbColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha)));

        // test active Switch, and overlayColor is set to null.
        tester.PumpWidget(BuildSwitch(active: true, useOverlay: false));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect()
                .Circle(color: activeThumbColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha)));

        // test inactive Switch with an overlayColor
        tester.PumpWidget(BuildSwitch());
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().Circle(color: inactivePressedOverlayColor));

        // test active Switch with an overlayColor
        tester.PumpWidget(BuildSwitch(active: true));
        tester.Press(Find.ByType<Switch>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().Circle(color: activePressedOverlayColor));

        tester.PumpWidget(BuildSwitch(focused: true));
        tester.PumpAndSettle();

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().Circle(color: hoverOverlayColor));
    }

    [Fact(DisplayName = "SwitchListTile respects trackOutlineColor in active/enabled states")]
    public void SwitchListTileRespectsTrackOutlineColorInActiveEnabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeEnabledTrackOutlineColor = new Color(0xFF000001);
        var activeDisabledTrackOutlineColor = new Color(0xFF000002);
        var inactiveEnabledTrackOutlineColor = new Color(0xFF000003);
        var inactiveDisabledTrackOutlineColor = new Color(0xFF000004);

        Color GetOutlineColor(IReadOnlySet<WidgetState> states)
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

        WidgetStateColor trackOutlineColor = WidgetStateColor.ResolveWith(GetOutlineColor);

        Widget BuildSwitchListTile(bool enabled, bool selected) => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new SwitchListTile(
                    value: selected,
                    trackOutlineColor: trackOutlineColor,
                    onChanged: enabled ? _ => { } : null)));

        tester.PumpWidget(BuildSwitchListTile(enabled: false, selected: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(color: inactiveDisabledTrackOutlineColor, style: PaintingStyle.Stroke));

        tester.PumpWidget(BuildSwitchListTile(enabled: false, selected: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(color: activeDisabledTrackOutlineColor, style: PaintingStyle.Stroke));

        tester.PumpWidget(BuildSwitchListTile(enabled: true, selected: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(color: inactiveEnabledTrackOutlineColor, style: PaintingStyle.Stroke));

        tester.PumpWidget(BuildSwitchListTile(enabled: true, selected: true));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(color: activeEnabledTrackOutlineColor, style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "SwitchListTile respects trackOutlineColor in hovered state")]
    public void SwitchListTileRespectsTrackOutlineColorInHoveredState()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredTrackColor = new Color(0xFF4caf50);

        Color GetTrackOutlineColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredTrackColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor outlineColor = WidgetStateColor.ResolveWith(GetTrackOutlineColor);

        Widget BuildSwitchListTile() => new MaterialApp(
            theme: new ThemeData(),
            home: BuildWrap(
                child: new StatefulBuilder(
                    builder: (context, setState) =>
                        new SwitchListTile(value: false, trackOutlineColor: outlineColor, onChanged: _ => { }))));

        tester.PumpWidget(BuildSwitchListTile());
        tester.PumpAndSettle();

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Switch>()));

        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints.RRect().RRect(color: hoveredTrackColor, style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "SwitchListTile.control widget should not request focus on traversal")]
    public void SwitchListTileControlWidgetShouldNotRequestFocusOnTraversal()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey firstChildKey = new LabeledGlobalKey<State>(null);
        GlobalKey secondChildKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Column(
                    children: [
                        new SwitchListTile(
                            value: true,
                            onChanged: value => { },
                            title: new Text("Hey", key: firstChildKey)),
                        new SwitchListTile(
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

    [Fact(DisplayName = "SwitchListTile uses ListTileTheme controlAffinity")]
    public void SwitchListTileUsesListTileThemeControlAffinity()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildView(ListTileControlAffinity controlAffinity) => new MaterialApp(
            home: new Material.Material(
                child: new ListTileTheme(
                    data: new ListTileThemeData(ControlAffinity: controlAffinity),
                    child: new SwitchListTile(
                        value: true,
                        title: new Text("SwitchListTile"),
                        onChanged: value => { }))));

        tester.PumpWidget(BuildView(ListTileControlAffinity.Leading));
        Finder leading = Find.Text("SwitchListTile");
        Offset offsetLeading = tester.GetTopLeft(leading);
        Assert.Equal(new Offset(92.0, 16.0), offsetLeading);

        tester.PumpWidget(BuildView(ListTileControlAffinity.Trailing));
        Finder trailing = Find.Text("SwitchListTile");
        Offset offsetTrailing = tester.GetTopLeft(trailing);
        Assert.Equal(new Offset(16.0, 16.0), offsetTrailing);

        tester.PumpWidget(BuildView(ListTileControlAffinity.Platform));
        Finder platform = Find.Text("SwitchListTile");
        Offset offsetPlatform = tester.GetTopLeft(platform);
        Assert.Equal(new Offset(16.0, 16.0), offsetPlatform);
    }

    [Fact(DisplayName = "SwitchListTile isThreeLine")]
    public void SwitchListTileIsThreeLine()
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
                            new SwitchListTile(
                                isThreeLine: isThreeLine,
                                title: new Text("A"),
                                subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM"),
                                value: false,
                                onChanged: null),
                            new SwitchListTile(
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
                tester.GetRect(Find.ByType<SwitchListTile>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 60.0 - 24.0, switchTop, 60.0, 40.0),
                tester.GetRect(Find.ByType<Switch>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 72.0),
                tester.GetRect(Find.ByType<SwitchListTile>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 60.0 - 24.0, height + 16, 60.0, 40.0),
                tester.GetRect(Find.ByType<Switch>().At(1)));
        }

        void ExpectThreeLine()
        {
            Assert.Equal(
                Rect.FromLTWH(0.0, 0.0, 800.0, height),
                tester.GetRect(Find.ByType<SwitchListTile>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 60.0 - 24.0, 8.0, 60.0, 40.0),
                tester.GetRect(Find.ByType<Switch>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 88.0),
                tester.GetRect(Find.ByType<SwitchListTile>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 60.0 - 24.0, height + 8.0, 60.0, 40.0),
                tester.GetRect(Find.ByType<Switch>().At(1)));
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

    [Fact(DisplayName = "SwitchListTile.adaptive isThreeLine")]
    public void SwitchListTileAdaptiveIsThreeLine()
    {
        using FrameworkDartTester tester = CreateTester();
        const double height = 300;
        const double switchTop = 130.0;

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
                            SwitchListTile.Adaptive(
                                isThreeLine: isThreeLine,
                                title: new Text("A"),
                                subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM"),
                                value: false,
                                onChanged: null),
                            SwitchListTile.Adaptive(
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
                tester.GetRect(Find.ByType<SwitchListTile>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 60.0 - 24.0, switchTop, 60.0, 40.0),
                tester.GetRect(Find.ByType<Switch>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 72.0),
                tester.GetRect(Find.ByType<SwitchListTile>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 60.0 - 24.0, height + 16, 60.0, 40.0),
                tester.GetRect(Find.ByType<Switch>().At(1)));
        }

        void ExpectThreeLine()
        {
            Assert.Equal(
                Rect.FromLTWH(0.0, 0.0, 800.0, height),
                tester.GetRect(Find.ByType<SwitchListTile>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 60.0 - 24.0, 8.0, 60.0, 40.0),
                tester.GetRect(Find.ByType<Switch>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 88.0),
                tester.GetRect(Find.ByType<SwitchListTile>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(800.0 - 60.0 - 24.0, height + 8.0, 60.0, 40.0),
                tester.GetRect(Find.ByType<Switch>().At(1)));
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

    [Fact(DisplayName = "Material3 - SwitchListTile activeThumbColor")]
    public void Material3SwitchListTileActiveThumbColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(
                builder: (context, setState) => new Material.Material(
                    child: new SwitchListTile(
                        value: true,
                        selected: true,
                        onChanged: _ => { },
                        activeColor: MaterialColors.Red[500],
                        activeThumbColor: MaterialColors.Yellow[500],
                        activeTrackColor: MaterialColors.Green[500],
                        title: new Text("title"))))));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(color: MaterialColors.Green[500])
                .RRect()
                .RRect(color: MaterialColors.Yellow[500]));
        RenderParagraph title = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.ByType<ListTile>(),
            matching: Find.Text("title")));
        Assert.Equal(MaterialColors.Yellow[500], title.Text.Style!.Color);
    }

    [Fact(DisplayName = "Material3 - SwitchListTile.adaptive activeThumbColor")]
    public void Material3SwitchListTileAdaptiveActiveThumbColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(
                builder: (context, setState) => new Material.Material(
                    child: SwitchListTile.Adaptive(
                        value: true,
                        selected: true,
                        onChanged: _ => { },
                        activeColor: MaterialColors.Red[500],
                        activeThumbColor: MaterialColors.Yellow[500],
                        activeTrackColor: MaterialColors.Green[500],
                        title: new Text("title"))))));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Switch>())),
            PaintPattern.Paints
                .RRect(color: MaterialColors.Green[500])
                .RRect()
                .RRect(color: MaterialColors.Yellow[500]));
        RenderParagraph title = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.ByType<ListTile>(),
            matching: Find.Text("title")));
        Assert.Equal(MaterialColors.Yellow[500], title.Text.Style!.Color);
    }

    [Fact(DisplayName = "SwitchListTile does not crash at zero area")]
    public void SwitchListTileDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Center(
                    child: SizedBox.Shrink(child: new SwitchListTile(value: true, onChanged: _ => { }))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SwitchListTile>()));
    }

    [Fact(DisplayName = "SwitchListTile horizontalTitleGap = 0.0")]
    public void SwitchListTileHorizontalTitleGap00()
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
                            child: new SwitchListTile(
                                controlAffinity: ListTileControlAffinity.Leading,
                                horizontalTitleGap: widgetHorizontalTitleGap,
                                value: true,
                                title: new Text("title"),
                                onChanged: _ => { }))))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(76.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(76.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, themeHorizontalTitleGap: 10, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(76.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(724.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(724.0, Right("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl, themeHorizontalTitleGap: 10, widgetHorizontalTitleGap: 0));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(724.0, Right("title"));
    }

    [Fact(DisplayName = "SwitchListTile horizontalTitleGap = (default) && ListTile minLeadingWidth = (default)")]
    public void SwitchListTileHorizontalTitleGapDefaultListTileMinLeadingWidthDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection) => new MaterialApp(
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new SwitchListTile(
                            controlAffinity: ListTileControlAffinity.Leading,
                            value: true,
                            title: new Text("title"),
                            onChanged: _ => { })))));

        double Left(string text) => tester.GetTopLeft(Find.Text(text)).Dx;
        double Right(string text) => tester.GetTopRight(Find.Text(text)).Dx;

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // horizontalTitleGap: ListTileDefaultValue.horizontalTitleGap (16.0)
        Assert.Equal(92.0, Left("title"));

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));

        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        // horizontalTitleGap: ListTileDefaultValue.horizontalTitleGap (16.0)
        Assert.Equal(708.0, Right("title"));
    }

    [Fact(DisplayName = "SwitchListTile horizontalTitleGap with visualDensity")]
    public void SwitchListTileHorizontalTitleGapWithVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(double? horizontalTitleGap = null, VisualDensity? visualDensity = null) => new MaterialApp(
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new SwitchListTile(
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
        Assert.Equal(78.0, Left("title"));

        // Pump another frame of the same widget to ensure the underlying render
        // object did not cache the original horizontalTitleGap calculation based on the
        // visualDensity
        tester.PumpWidget(BuildFrame(
            horizontalTitleGap: 10.0,
            visualDensity: new VisualDensity(horizontal: VisualDensity.MinimumDensity)));
        Assert.Equal(new Size(800.0, 56.0), tester.GetSize(Find.ByType<ListTile>()));
        Assert.Equal(78.0, Left("title"));
    }

    [Fact(DisplayName = "SwitchListTile minVerticalPadding = 80.0 Material 3")]
    public void SwitchListTileMinVerticalPadding800Material3()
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
                            child: new SwitchListTile(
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

    [Fact(DisplayName = "SwitchListTile minVerticalPadding = 80.0 Material 2")]
    public void SwitchListTileMinVerticalPadding800Material2()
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
                            child: new SwitchListTile(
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

    [Fact(DisplayName = "SwitchListTile minLeadingWidth = 60.0")]
    public void SwitchListTileMinLeadingWidth600()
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
                            child: new SwitchListTile(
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

    [Fact(DisplayName = "SwitchListTile minTileHeight")]
    public void SwitchListTileMinTileHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection, double? minTileHeight = null) => new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new SwitchListTile(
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
}
