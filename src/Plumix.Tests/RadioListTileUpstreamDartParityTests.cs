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

// Dart parity source: material_ui/test/radio_list_tile_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class RadioListTileUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Widget BuildWrap(Widget? child = null) => new MediaQuery(
        data: new MediaQueryData(),
        child: new Directionality(textDirection: TextDirection.Ltr, child: new Material.Material(child: child)));

    [Fact(DisplayName = "RadioListTile should initialize according to groupValue")]
    public void RadioListTileShouldInitializeAccordingToGroupValue()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> values = [0, 1, 2];
        int? selectedValue = null;
        // Constructor parameters are required for [RadioListTile], but they are
        // irrelevant when searching with [find.byType].
        Type radioListTileType = new RadioListTile<int?>(value: 0, groupValue: 0).GetType();

        List<RadioListTile<int?>> generatedRadioListTiles = null!;
        List<RadioListTile<int?>> FindTiles() => Find.ByType(radioListTileType).Evaluate().Select(
            Widget (Element element) => element.Widget).Cast<RadioListTile<int?>>().ToList();

        Widget BuildFrame() => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new Scaffold(
                    body: ListView.Builder(
                        itemCount: values.Count,
                        itemBuilder: (context, index) => new RadioListTile<int?>(
                            onChanged: value => setState(() => selectedValue = value),
                            value: values[index],
                            groupValue: selectedValue,
                            title: new Text(values[index].ToString()))))));

        tester.PumpWidget(BuildFrame());
        generatedRadioListTiles = FindTiles();

        Assert.False(generatedRadioListTiles[0].Checked);
        Assert.False(generatedRadioListTiles[1].Checked);
        Assert.False(generatedRadioListTiles[2].Checked);

        selectedValue = 1;

        tester.PumpWidget(BuildFrame());
        generatedRadioListTiles = FindTiles();

        Assert.False(generatedRadioListTiles[0].Checked);
        Assert.True(generatedRadioListTiles[1].Checked);
        Assert.False(generatedRadioListTiles[2].Checked);
    }

    [Fact(DisplayName = "RadioListTile forwards statesController to ListTile")]
    public void RadioListTileForwardsStatesControllerToListTile()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new WidgetStatesController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                value: 1,
                groupValue: 1,
                onChanged: _ => { },
                statesController: controller)));

        ListTile tile = tester.Widget<ListTile>(Find.ByType<ListTile>());

        Assert.Same(controller, tile.StatesController);
    }

    [Fact(DisplayName = "RadioListTile simple control test")]
    public void RadioListTileSimpleControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        Key titleKey = new UniqueKey();
        List<int?> log = [];

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                key: key,
                value: 1,
                groupValue: 2,
                onChanged: log.Add,
                title: new Text("Title", key: titleKey))));

        tester.Tap(Find.ByKey(key));

        Assert.Equal(new int?[] { 1 }, log);
        log.Clear();

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                key: key,
                value: 1,
                groupValue: 1,
                onChanged: log.Add,
                activeColor: MaterialColors.Green[500],
                title: new Text("Title", key: titleKey))));

        tester.Tap(Find.ByKey(key));

        Assert.Empty(log);

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                key: key,
                value: 1,
                groupValue: 2,
                title: new Text("Title", key: titleKey))));

        tester.Tap(Find.ByKey(key));

        Assert.Empty(log);

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                key: key,
                value: 1,
                groupValue: 2,
                onChanged: log.Add,
                title: new Text("Title", key: titleKey))));

        tester.Tap(Find.ByKey(titleKey));

        Assert.Equal(new int?[] { 1 }, log);
    }

    [Fact(DisplayName = "RadioListTile control tests")]
    public void RadioListTileControlTests()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> values = [0, 1, 2];
        int? selectedValue = null;
        // Constructor parameters are required for [Radio], but they are irrelevant
        // when searching with [find.byType].
        Type radioType = new Radio<int?>(value: 0, groupValue: 0).GetType();
        List<object?> log = [];

        Widget BuildFrame() => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new Scaffold(
                    body: ListView.Builder(
                        itemCount: values.Count,
                        itemBuilder: (context, index) => new RadioListTile<int?>(
                            onChanged: value =>
                            {
                                log.Add(value);
                                setState(() => selectedValue = value);
                            },
                            value: values[index],
                            groupValue: selectedValue,
                            title: new Text(values[index].ToString()))))));

        // Tests for tapping between [Radio] and [ListTile]
        tester.PumpWidget(BuildFrame());
        tester.Tap(Find.Text("1"));
        log.Add("-");
        tester.Tap(Find.ByType(radioType).At(2));
        Assert.Equal(new object?[] { 1, "-", 2 }, log);
        log.Add("-");
        tester.Tap(Find.Text("1"));

        log.Clear();
        selectedValue = null;

        // Tests for tapping across [Radio]s exclusively
        tester.PumpWidget(BuildFrame());
        tester.Tap(Find.ByType(radioType).At(1));
        log.Add("-");
        tester.Tap(Find.ByType(radioType).At(2));
        Assert.Equal(new object?[] { 1, "-", 2 }, log);

        log.Clear();
        selectedValue = null;

        // Tests for tapping across [ListTile]s exclusively
        tester.PumpWidget(BuildFrame());
        tester.Tap(Find.Text("1"));
        log.Add("-");
        tester.Tap(Find.Text("2"));
        Assert.Equal(new object?[] { 1, "-", 2 }, log);
    }

    [Fact(DisplayName = "Selected RadioListTile should not trigger onChanged")]
    public void SelectedRadioListTileShouldNotTriggerOnChanged()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/30311
        List<int> values = [0, 1, 2];
        int? selectedValue = null;
        // Constructor parameters are required for [Radio], but they are irrelevant
        // when searching with [find.byType].
        Type radioType = new Radio<int?>(value: 0, groupValue: 0).GetType();
        List<int?> log = [];

        Widget BuildFrame() => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new Scaffold(
                    body: ListView.Builder(
                        itemCount: values.Count,
                        itemBuilder: (context, index) => new RadioListTile<int?>(
                            onChanged: value =>
                            {
                                log.Add(value);
                                setState(() => selectedValue = value);
                            },
                            value: values[index],
                            groupValue: selectedValue,
                            title: new Text(values[index].ToString()))))));

        tester.PumpWidget(BuildFrame());
        tester.Tap(Find.Text("0"));
        tester.Pump();
        Assert.Equal(new int?[] { 0 }, log);

        tester.Tap(Find.Text("0"));
        tester.Pump();
        Assert.Equal(new int?[] { 0 }, log);

        tester.Tap(Find.ByType(radioType).At(0));
        tester.Pump();
        Assert.Equal(new int?[] { 0 }, log);
    }

    [Fact(DisplayName = "Selected RadioListTile should trigger onChanged when toggleable")]
    public void SelectedRadioListTileShouldTriggerOnChangedWhenToggleable()
    {
        using FrameworkDartTester tester = CreateTester();
        List<int> values = [0, 1, 2];
        int? selectedValue = null;
        // Constructor parameters are required for [Radio], but they are irrelevant
        // when searching with [find.byType].
        Type radioType = new Radio<int?>(value: 0, groupValue: 0).GetType();
        List<int?> log = [];

        Widget BuildFrame() => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new Scaffold(
                    body: ListView.Builder(
                        itemCount: values.Count,
                        itemBuilder: (context, index) => new RadioListTile<int?>(
                            onChanged: value =>
                            {
                                log.Add(value);
                                setState(() => selectedValue = value);
                            },
                            toggleable: true,
                            value: values[index],
                            groupValue: selectedValue,
                            title: new Text(values[index].ToString()))))));

        tester.PumpWidget(BuildFrame());
        tester.Tap(Find.Text("0"));
        tester.Pump();
        Assert.Equal(new int?[] { 0 }, log);

        tester.Tap(Find.Text("0"));
        tester.Pump();
        Assert.Equal(new int?[] { 0, null }, log);

        tester.Tap(Find.ByType(radioType).At(0));
        tester.Pump();
        Assert.Equal(new int?[] { 0, null, 0 }, log);
    }

    [Fact(DisplayName = "RadioListTile can be toggled when toggleable is set")]
    public void RadioListTileCanBeToggledWhenToggleableIsSet()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        List<int?> log = [];

        tester.PumpWidget(new Material.Material(
            child: new Center(
                child: new Radio<int?>(key: key, value: 1, groupValue: 2, onChanged: log.Add, toggleable: true))));

        tester.Tap(Find.ByKey(key));

        Assert.Equal(new int?[] { 1 }, log);
        log.Clear();

        tester.PumpWidget(new Material.Material(
            child: new Center(
                child: new Radio<int?>(key: key, value: 1, groupValue: 1, onChanged: log.Add, toggleable: true))));

        tester.Tap(Find.ByKey(key));

        Assert.Equal(new int?[] { null }, log);
        log.Clear();

        tester.PumpWidget(new Material.Material(
            child: new Center(child: new Radio<int?>(key: key, value: 1, onChanged: log.Add, toggleable: true))));

        tester.Tap(Find.ByKey(key));

        Assert.Equal(new int?[] { 1 }, log);
    }

    [Fact(DisplayName = "RadioListTile semantics")]
    public void RadioListTileSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                value: 1,
                groupValue: 2,
                onChanged: i => { },
                title: new Text("Title"),
                internalAddSemanticForOnTap: true)));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children: [
                    new TestSemantics(
                        id: 1,
                        flags: SemanticsFlags.IsButton | SemanticsFlags.HasCheckedState
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled
                            | SemanticsFlags.IsInMutuallyExclusiveGroup
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasSelectedState,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        label: "Title",
                        textDirection: TextDirection.Ltr),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                value: 2,
                groupValue: 2,
                onChanged: i => { },
                title: new Text("Title"),
                internalAddSemanticForOnTap: true)));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children: [
                    new TestSemantics(
                        id: 1,
                        flags: SemanticsFlags.IsButton | SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled
                            | SemanticsFlags.IsInMutuallyExclusiveGroup
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasSelectedState,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        label: "Title",
                        textDirection: TextDirection.Ltr),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                value: 1,
                groupValue: 2,
                title: new Text("Title"),
                internalAddSemanticForOnTap: true)));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children: [
                    new TestSemantics(
                        id: 1,
                        flags: SemanticsFlags.HasCheckedState | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsInMutuallyExclusiveGroup
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasSelectedState,
                        actions: SemanticsActions.Focus,
                        label: "Title",
                        textDirection: TextDirection.Ltr),
                ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                value: 2,
                groupValue: 2,
                title: new Text("Title"),
                internalAddSemanticForOnTap: true)));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children: [
                    new TestSemantics(
                        id: 1,
                        flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsInMutuallyExclusiveGroup
                            | SemanticsFlags.HasSelectedState,
                        label: "Title",
                        textDirection: TextDirection.Ltr),
                ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "RadioListTile has semantic events")]
    public void RadioListTileHasSemanticEvents()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        Key key = new UniqueKey();
        object? semanticEvent = null;
        int? radioValue = 2;
        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            message => semanticEvent = message);

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                key: key,
                value: 1,
                groupValue: radioValue,
                onChanged: i => radioValue = i,
                title: new Text("Title"))));

        tester.Tap(Find.ByKey(key));
        tester.Pump();
        RenderObject @object = tester.FirstRenderObject<RenderObject>(Find.ByKey(key));

        Assert.Equal(1, radioValue);
        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["type"] = "tap",
                ["nodeId"] = @object.DebugSemantics!.Id,
                ["data"] = new Dictionary<string, object?>(),
            },
            semanticEvent);
        Assert.True(@object.DebugSemantics!.GetSemanticsData().HasAction(SemanticsActions.Tap));

        semantics.Dispose();
        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            null);
    }

    [Fact(DisplayName = "RadioListTile can autofocus unless disabled.")]
    public void RadioListTileCanAutofocusUnlessDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey childKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                value: 1,
                groupValue: 2,
                onChanged: _ => { },
                title: new Text("Title", key: childKey),
                autofocus: true)));

        tester.Pump();
        Assert.True(Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<int?>(
                value: 1,
                groupValue: 2,
                title: new Text("Title", key: childKey),
                autofocus: true)));

        tester.Pump();
        Assert.False(Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);
    }

    [Fact(DisplayName = "RadioListTile contentPadding test")]
    public void RadioListTileContentPaddingTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Type radioType = new Radio<bool>(groupValue: true, value: true).GetType();

        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new RadioListTile<bool>(
                    groupValue: true,
                    value: true,
                    title: new Text("Title"),
                    onChanged: _ => { },
                    contentPadding: EdgeInsets.FromLTRB(8, 10, 15, 20)))));

        Rect paddingRect = tester.GetRect(Find.ByType<SafeArea>());
        Rect radioRect = tester.GetRect(Find.ByType(radioType));
        Rect titleRect = tester.GetRect(Find.Text("Title"));

        // Get the taller Rect of the Radio and Text widgets
        var tallerRect = radioRect.Height > titleRect.Height ? radioRect : titleRect;

        // Get the extra height between the tallerRect and ListTile height
        double extraHeight = 56 - tallerRect.Height;

        // Check for correct top and bottom padding
        Assert.Equal(tallerRect.Top - extraHeight / 2 - 10, paddingRect.Top); //top padding
        Assert.Equal(tallerRect.Bottom + extraHeight / 2 + 20, paddingRect.Bottom); //bottom padding

        // Check for correct left and right padding
        Assert.Equal(radioRect.Left - 8, paddingRect.Left); //left padding
        Assert.Equal(titleRect.Right + 15, paddingRect.Right); //right padding
    }

    [Fact(DisplayName = "RadioListTile respects shape")]
    public void RadioListTileRespectsShape()
    {
        using FrameworkDartTester tester = CreateTester();
        ShapeBorder shapeBorder = new RoundedRectangleBorder(
            borderRadius: BorderRadius.Horizontal(right: Radius.Circular(100)));

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new RadioListTile<bool>(
                    value: true,
                    groupValue: true,
                    title: new Text("Title"),
                    shape: shapeBorder))));

        Assert.Equal(shapeBorder, tester.Widget<InkWell>(Find.ByType<InkWell>()).CustomBorder);
    }

    [Fact(DisplayName = "RadioListTile respects tileColor")]
    public void RadioListTileRespectsTileColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color tileColor = MaterialColors.Red.Shade500;

        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new RadioListTile<bool>(
                    value: false,
                    groupValue: true,
                    title: new Text("Title"),
                    tileColor: tileColor))));

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: tileColor));
    }

    [Fact(DisplayName = "RadioListTile respects selectedTileColor")]
    public void RadioListTileRespectsSelectedTileColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color selectedTileColor = MaterialColors.Green.Shade500;

        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new RadioListTile<bool>(
                    value: false,
                    groupValue: true,
                    title: new Text("Title"),
                    selected: true,
                    selectedTileColor: selectedTileColor))));

        PaintAssert.Paints(Find.ByType<Material.Material>(), PaintPattern.Paints.Rect(color: selectedTileColor));
    }

    [Fact(DisplayName = "RadioListTile selected item text Color")]
    public void RadioListTileSelectedItemTextColor()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/pull/76906
        var activeColor = new Color(0xff00ff00);

        Widget BuildFrame(Color? activeColor = null, Color? fillColor = null) => new MaterialApp(
            theme: new ThemeData(
                radioTheme: new RadioThemeData(
                    FillColor: WidgetStateProperty<Color?>.ResolveWith(
                        states => states.Contains(WidgetState.Selected) ? fillColor : null))),
            home: new Scaffold(
                body: new Center(
                    child: new RadioListTile<bool>(
                        activeColor: activeColor,
                        selected: true,
                        title: new Text("title"),
                        value: false,
                        groupValue: true,
                        onChanged: newValue => { }))));

        Color? TextColor(string text) => tester.RenderObject<RenderParagraph>(Find.Text(text)).Text.Style?.Color;

        tester.PumpWidget(BuildFrame(fillColor: activeColor));
        Assert.Equal(activeColor, TextColor("title"));

        tester.PumpWidget(BuildFrame(activeColor: activeColor));
        Assert.Equal(activeColor, TextColor("title"));
    }

    [Fact(DisplayName = "RadioListTile respects visualDensity")]
    public void RadioListTileRespectsVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        void BuildTest(VisualDensity visualDensity) => tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new RadioListTile<bool>(
                    key: key,
                    value: false,
                    groupValue: true,
                    onChanged: value => { },
                    autofocus: true,
                    visualDensity: visualDensity))));

        BuildTest(VisualDensity.Standard);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(key));
        tester.PumpAndSettle();
        Assert.Equal(new Size(800, 56), box.Size);
    }

    [Fact(DisplayName = "RadioListTile respects focusNode")]
    public void RadioListTileRespectsFocusNode()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey childKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new RadioListTile<bool>(
                    value: false,
                    groupValue: true,
                    title: new Text("A", key: childKey),
                    onChanged: value => { }))));

        tester.Pump();
        FocusNode tileNode = Focus.Of(childKey.CurrentContext!);
        tileNode.RequestFocus();
        tester.Pump(); // Let the focus take effect.
        Assert.True(Focus.Of(childKey.CurrentContext!).HasPrimaryFocus);
        Assert.True(tileNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "RadioListTile onFocusChange callback")]
    public void RadioListTileOnFocusChangeCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        var node = new FocusNode(debugLabel: "RadioListTile onFocusChange");
        AddTearDown(() => node.Dispose());

        bool gotFocus = false;
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new RadioListTile<bool>(
                    value: true,
                    focusNode: node,
                    onFocusChange: focused => gotFocus = focused,
                    onChanged: value => { },
                    groupValue: true))));

        node.RequestFocus();
        tester.Pump();
        Assert.True(gotFocus);
        Assert.True(node.HasFocus);

        node.Unfocus();
        tester.Pump();
        Assert.False(gotFocus);
        Assert.False(node.HasFocus);
    }

    [DebugOnlyFact(DisplayName = "Radio changes mouse cursor when hovered")]
    public void RadioChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test Radio() constructor
        tester.PumpWidget(BuildWrap(
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new RadioListTile<int?>(
                    mouseCursor: SystemMouseCursors.Text,
                    value: 1,
                    onChanged: v => { },
                    groupValue: 2))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<Radio<int?>>()));

        tester.Pump();

        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));

        // Test default cursor
        tester.PumpWidget(BuildWrap(
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new RadioListTile<int?>(value: 1, onChanged: v => { }, groupValue: 2))));

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));

        // Test default cursor when disabled
        tester.PumpWidget(BuildWrap(
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new RadioListTile<int?>(value: 1, groupValue: 2))));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
    }

    [Fact(DisplayName = "RadioListTile respects fillColor in enabled/disabled states")]
    public void RadioListTileRespectsFillColorInEnabledDisabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeEnabledFillColor = new Color(0xFF000001);
        var activeDisabledFillColor = new Color(0xFF000002);
        var inactiveEnabledFillColor = new Color(0xFF000003);
        var inactiveDisabledFillColor = new Color(0xFF000004);

        Color GetFillColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activeDisabledFillColor;
                }

                return inactiveDisabledFillColor;
            }

            if (states.Contains(WidgetState.Selected))
            {
                return activeEnabledFillColor;
            }

            return inactiveEnabledFillColor;
        }

        WidgetStateColor fillColor = WidgetStateColor.ResolveWith(GetFillColor);

        int? groupValue = 0;
        Widget BuildApp(bool enabled) => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new RadioListTile<int?>(
                    value: 0,
                    fillColor: fillColor,
                    onChanged: enabled ? newValue => setState(() => groupValue = newValue) : null,
                    groupValue: groupValue)));

        tester.PumpWidget(BuildApp(enabled: true));

        // Selected and enabled.
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints
                .Rect()
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: activeEnabledFillColor)
                .Circle(color: activeEnabledFillColor));

        // Check when the radio isn't selected.
        groupValue = 1;
        tester.PumpWidget(BuildApp(enabled: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints
                .Rect()
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: inactiveEnabledFillColor, style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // Check when the radio is selected, but disabled.
        groupValue = 0;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints
                .Rect()
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: activeDisabledFillColor)
                .Circle(color: activeDisabledFillColor));

        // Check when the radio is unselected and disabled.
        groupValue = 1;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints
                .Rect()
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: inactiveDisabledFillColor, style: PaintingStyle.Stroke, strokeWidth: 2.0));
    }

    [Fact(DisplayName = "RadioListTile respects fillColor in hovered state")]
    public void RadioListTileRespectsFillColorInHoveredState()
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

        int? groupValue = 0;
        Widget BuildApp() => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new RadioListTile<int?>(
                    value: 0,
                    fillColor: fillColor,
                    onChanged: newValue => setState(() => groupValue = newValue),
                    groupValue: groupValue)));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Radio<int?>>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints
                .Rect()
                .Circle()
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: hoveredFillColor));
    }

    [Fact(DisplayName = "Material3 - RadioListTile respects hoverColor")]
    public void Material3RadioListTileRespectsHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        int? groupValue = 0;
        Color? hoverColor = MaterialColors.Orange[500];
        var theme = new ThemeData();
        Widget BuildApp(bool enabled = true) => BuildWrap(
            child: new MaterialApp(
                theme: theme,
                home: new StatefulBuilder(
                    builder: (context, setState) => new RadioListTile<int?>(
                        value: 0,
                        onChanged: enabled ? newValue => setState(() => groupValue = newValue) : null,
                        hoverColor: hoverColor,
                        groupValue: groupValue))));

        tester.PumpWidget(BuildApp());

        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints
                .Rect()
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Primary)
                .Circle(color: theme.ColorScheme.Primary));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Radio<int?>>()));

        // Check when the radio isn't selected.
        groupValue = 1;
        tester.PumpWidget(BuildApp());
        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints.Rect().Circle(color: hoverColor).Circle(color: MaterialColors.Transparent));

        // Check when the radio is selected, but disabled.
        groupValue = 0;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints
                .Rect()
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.OnSurface.WithOpacity(0.38))
                .Circle(color: theme.ColorScheme.OnSurface.WithOpacity(0.38)));
    }

    [Fact(DisplayName = "Material3 - RadioListTile respects overlayColor in active/pressed/hovered states")]
    public void Material3RadioListTileRespectsOverlayColorInActivePressedHoveredStates()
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

        Widget BuildRadio(bool active = false, bool useOverlay = true) => new MaterialApp(
            home: new Material.Material(
                child: new RadioListTile<bool>(
                    value: active,
                    groupValue: true,
                    onChanged: _ => { },
                    fillColor: new WidgetStatePropertyAll<Color?>(fillColor),
                    overlayColor: useOverlay ? WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor) : null,
                    hoverColor: hoverColor)));

        tester.PumpWidget(BuildRadio(useOverlay: false));
        tester.Press(Find.ByType<Radio<bool>>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Rect(color: new Color(0x00000000))
                .Rect(color: new Color(0x66bcbcbc))
                .Circle(color: fillColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha), radius: 20.0));

        tester.PumpWidget(BuildRadio(active: true, useOverlay: false));
        tester.Press(Find.ByType<Radio<bool>>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Rect(color: new Color(0x00000000))
                .Rect(color: new Color(0x66bcbcbc))
                .Circle(color: fillColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha), radius: 20.0));

        tester.PumpWidget(BuildRadio());
        tester.Press(Find.ByType<Radio<bool>>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Rect(color: new Color(0x00000000))
                .Rect(color: new Color(0x66bcbcbc))
                .Circle(color: inactivePressedOverlayColor, radius: 20.0));

        tester.PumpWidget(BuildRadio(active: true));
        tester.Press(Find.ByType<Radio<bool>>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Rect(color: new Color(0x00000000))
                .Rect(color: new Color(0x66bcbcbc))
                .Circle(color: activePressedOverlayColor, radius: 20.0));

        // Start hovering.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Radio<bool>>()));
        tester.PumpAndSettle();

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildRadio());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Rect(color: new Color(0x00000000))
                .Rect(color: new Color(0x0a000000))
                .Circle(color: hoverOverlayColor, radius: 20.0));
    }

    [Fact(DisplayName = "RadioListTile respects splashRadius")]
    public void RadioListTileRespectsSplashRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        const double splashRadius = 30;
        Widget BuildApp() => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new RadioListTile<int?>(
                    value: 0,
                    onChanged: _ => { },
                    hoverColor: MaterialColors.Orange[500],
                    groupValue: 0,
                    splashRadius: splashRadius)));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Radio<int?>>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByWidgetPredicate(widget => widget is Radio<int?>))),
            PaintPattern.Paints.Circle(color: MaterialColors.Orange[500], radius: splashRadius));
    }

    [Fact(DisplayName = "Radio respects materialTapTargetSize")]
    public void RadioRespectsMaterialTapTargetSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<bool>(groupValue: true, value: true, onChanged: newValue => { })));

        // default test
        Assert.Equal(new Size(40.0, 40.0), tester.GetSize(Find.ByType<Radio<bool>>()));

        tester.PumpWidget(BuildWrap(
            child: new RadioListTile<bool>(
                materialTapTargetSize: MaterialTapTargetSize.Padded,
                groupValue: true,
                value: true,
                onChanged: newValue => { })));

        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(Find.ByType<Radio<bool>>()));
    }

    [Fact(DisplayName = "RadioListTile.control widget should not request focus on traversal")]
    public void RadioListTileControlWidgetShouldNotRequestFocusOnTraversal()
    {
        using FrameworkDartTester tester = CreateTester();
        GlobalKey firstChildKey = new LabeledGlobalKey<State>(null);
        GlobalKey secondChildKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Column(
                    children: [
                        new RadioListTile<bool>(
                            value: true,
                            groupValue: true,
                            onChanged: value => { },
                            title: new Text("Hey", key: firstChildKey)),
                        new RadioListTile<bool>(
                            value: true,
                            groupValue: true,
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

    [Fact(DisplayName = "RadioListTile.adaptive shows the correct radio platform widget")]
    public void RadioListTileAdaptiveShowsTheCorrectRadioPlatformWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp(TargetPlatform platform) => new MaterialApp(
            theme: new ThemeData(platform: platform),
            home: new Material.Material(
                child: new Center(
                    child: RadioListTile<int?>.Adaptive(value: 1, groupValue: 2, onChanged: _ => { }))));

        foreach (TargetPlatform platform in new TargetPlatform[] { TargetPlatform.IOS, TargetPlatform.MacOS })
        {
            tester.PumpWidget(BuildApp(platform));
            tester.PumpAndSettle();

            Finds.OneWidget(Find.ByType<CupertinoRadio<int?>>());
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

            Finds.Nothing(Find.ByType<CupertinoRadio<int?>>());
        }
    }

    private FeedbackTester _feedback = new();

    [Fact(DisplayName = "feedback RadioListTile respects enableFeedback")]
    public void FeedbackRadioListTileRespectsEnableFeedback()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        void BuildTest(bool enableFeedback) => tester.PumpWidget(BuildWrap(
            child: new Center(
                child: new RadioListTile<bool>(
                    key: key,
                    value: false,
                    groupValue: true,
                    selected: true,
                    onChanged: value => { },
                    enableFeedback: enableFeedback))));

        BuildTest(false);
        tester.Tap(Find.ByKey(key));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);

        BuildTest(true);
        tester.Tap(Find.ByKey(key));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(
        DisplayName = "Material 2 Material2 - RadioListTile respects overlayColor in active/pressed/hovered "
            + "states")]
    public void Material2Material2RadioListTileRespectsOverlayColorInActivePressedHoveredStates()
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

        Widget BuildRadio(bool active = false, bool useOverlay = true) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new RadioListTile<bool>(
                    value: active,
                    groupValue: true,
                    onChanged: _ => { },
                    fillColor: new WidgetStatePropertyAll<Color?>(fillColor),
                    overlayColor: useOverlay ? WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor) : null,
                    hoverColor: hoverColor)));

        tester.PumpWidget(BuildRadio(useOverlay: false));
        tester.Press(Find.ByType<Radio<bool>>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Circle()
                .Circle(color: fillColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha), radius: 20));

        tester.PumpWidget(BuildRadio(active: true, useOverlay: false));
        tester.Press(Find.ByType<Radio<bool>>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Circle()
                .Circle(color: fillColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha), radius: 20));

        tester.PumpWidget(BuildRadio());
        tester.Press(Find.ByType<Radio<bool>>());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints.Circle().Circle(color: inactivePressedOverlayColor, radius: 20));

        // Start hovering.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Radio<bool>>()));
        tester.PumpAndSettle();

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildRadio());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints.Circle(color: hoverOverlayColor, radius: 20));
    }

    [Fact(DisplayName = "Material 2 Material2 - RadioListTile respects hoverColor")]
    public void Material2Material2RadioListTileRespectsHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        int? groupValue = 0;
        Color? hoverColor = MaterialColors.Orange[500];
        Widget BuildApp(bool enabled = true) => BuildWrap(
            child: new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new StatefulBuilder(
                    builder: (context, setState) => new RadioListTile<int?>(
                        value: 0,
                        onChanged: enabled ? newValue => setState(() => groupValue = newValue) : null,
                        hoverColor: hoverColor,
                        groupValue: groupValue))));

        tester.PumpWidget(BuildApp());

        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints
                .Rect()
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: new Color(0xff2196f3))
                .Circle(color: new Color(0xff2196f3)));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Radio<int?>>()));

        // Check when the radio isn't selected.
        groupValue = 1;
        tester.PumpWidget(BuildApp());
        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints.Rect().Circle(color: hoverColor).Circle(color: MaterialColors.Transparent));

        // Check when the radio is selected, but disabled.
        groupValue = 0;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints
                .Rect()
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: new Color(0x61000000))
                .Circle(color: new Color(0x61000000)));
    }

    [Fact(DisplayName = "RadioListTile uses ListTileTheme controlAffinity")]
    public void RadioListTileUsesListTileThemeControlAffinity()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildListTile(ListTileControlAffinity controlAffinity) => new MaterialApp(
            home: new Material.Material(
                child: new ListTileTheme(
                    data: new ListTileThemeData(ControlAffinity: controlAffinity),
                    child: new RadioListTile<double>(
                        value: 0.5,
                        groupValue: 1.0,
                        title: new Text("RadioListTile"),
                        onChanged: value => { }))));

        tester.PumpWidget(BuildListTile(ListTileControlAffinity.Leading));
        Finder leading = Find.Text("RadioListTile");
        Offset offsetLeading = tester.GetTopLeft(leading);
        Assert.Equal(new Offset(72.0, 16.0), offsetLeading);

        tester.PumpWidget(BuildListTile(ListTileControlAffinity.Trailing));
        Finder trailing = Find.Text("RadioListTile");
        Offset offsetTrailing = tester.GetTopLeft(trailing);
        Assert.Equal(new Offset(16.0, 16.0), offsetTrailing);

        tester.PumpWidget(BuildListTile(ListTileControlAffinity.Platform));
        Finder platform = Find.Text("RadioListTile");
        Offset offsetPlatform = tester.GetTopLeft(platform);
        Assert.Equal(new Offset(72.0, 16.0), offsetPlatform);
    }

    [Fact(DisplayName = "RadioListTile renders with default scale")]
    public void RadioListTileRendersWithDefaultScale()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(child: new RadioListTile<bool>(value: false, groupValue: false))));

        Finder transformFinder = Find.Ancestor(of: Find.ByType<Radio<bool>>(), matching: Find.ByType<Transform>());

        Finds.Nothing(transformFinder);
    }

    [Fact(DisplayName = "RadioListTile respects radioScaleFactor")]
    public void RadioListTileRespectsRadioScaleFactor()
    {
        using FrameworkDartTester tester = CreateTester();
        const double scale = 1.4;
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new RadioListTile<bool>(value: false, groupValue: false, radioScaleFactor: scale))));

        Transform widget = tester.Widget<Transform>(Find.Ancestor(
            of: Find.ByType<Radio<bool>>(),
            matching: Find.ByType<Transform>()));

        Assert.Equal(scale, widget.Matrix.GetMaxScaleOnAxis());
    }

    [Fact(DisplayName = "RadioListTile isThreeLine")]
    public void RadioListTileIsThreeLine()
    {
        using FrameworkDartTester tester = CreateTester();
        const double height = 300;
        const double size = 40.0;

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
                            new RadioListTile<int?>(
                                isThreeLine: isThreeLine,
                                title: new Text("A"),
                                subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM"),
                                value: 0,
                                groupValue: 1),
                            new RadioListTile<int?>(
                                isThreeLine: isThreeLine,
                                title: new Text("A"),
                                subtitle: new Text("A"),
                                value: 0,
                                groupValue: 2),
                        ]))));

        void ExpectTwoLine()
        {
            Assert.Equal(
                Rect.FromLTWH(0.0, 0.0, 800.0, height),
                tester.GetRect(Find.ByType<RadioListTile<int?>>().At(0)));
            Assert.Equal(Rect.FromLTWH(16.0, 130.0, size, size), tester.GetRect(Find.ByType<Radio<int?>>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 72.0),
                tester.GetRect(Find.ByType<RadioListTile<int?>>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(16.0, height + 16, size, size),
                tester.GetRect(Find.ByType<Radio<int?>>().At(1)));
        }

        void ExpectThreeLine()
        {
            Assert.Equal(
                Rect.FromLTWH(0.0, 0.0, 800.0, height),
                tester.GetRect(Find.ByType<RadioListTile<int?>>().At(0)));
            Assert.Equal(Rect.FromLTWH(16.0, 8.0, size, size), tester.GetRect(Find.ByType<Radio<int?>>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 88.0),
                tester.GetRect(Find.ByType<RadioListTile<int?>>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(16.0, height + 8.0, size, size),
                tester.GetRect(Find.ByType<Radio<int?>>().At(1)));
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

    [Fact(DisplayName = "RadioListTile.adaptive isThreeLine")]
    public void RadioListTileAdaptiveIsThreeLine()
    {
        using FrameworkDartTester tester = CreateTester();
        const double height = 300;
        const double size = 18.0;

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
                            RadioListTile<int?>.Adaptive(
                                isThreeLine: isThreeLine,
                                title: new Text("A"),
                                subtitle: new Text("A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM"),
                                value: 0,
                                groupValue: 1),
                            RadioListTile<int?>.Adaptive(
                                isThreeLine: isThreeLine,
                                title: new Text("A"),
                                subtitle: new Text("A"),
                                value: 0,
                                groupValue: 2),
                        ]))));

        void ExpectTwoLine()
        {
            Assert.Equal(
                Rect.FromLTWH(0.0, 0.0, 800.0, height),
                tester.GetRect(Find.ByType<RadioListTile<int?>>().At(0)));
            Assert.Equal(Rect.FromLTWH(16.0, 141.0, size, size), tester.GetRect(Find.ByType<Radio<int?>>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 72.0),
                tester.GetRect(Find.ByType<RadioListTile<int?>>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(16.0, height + 27.0, size, size),
                tester.GetRect(Find.ByType<Radio<int?>>().At(1)));
        }

        void ExpectThreeLine()
        {
            Assert.Equal(
                Rect.FromLTWH(0.0, 0.0, 800.0, height),
                tester.GetRect(Find.ByType<RadioListTile<int?>>().At(0)));
            Assert.Equal(Rect.FromLTWH(16.0, 8.0, size, size), tester.GetRect(Find.ByType<Radio<int?>>().At(0)));
            Assert.Equal(
                Rect.FromLTWH(0.0, height, 800.0, 88.0),
                tester.GetRect(Find.ByType<RadioListTile<int?>>().At(1)));
            Assert.Equal(
                Rect.FromLTWH(16.0, height + 8.0, size, size),
                tester.GetRect(Find.ByType<Radio<int?>>().At(1)));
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
                    child: new RadioListTile<bool>(
                        titleAlignment: titleAlignment,
                        controlAffinity: ListTileControlAffinity.Leading,
                        value: true,
                        groupValue: true,
                        onChanged: newValue => { },
                        title: new SizedBox(width: 20.0, height: titleHeight),
                        secondary: new SizedBox(key: secondaryKey, width: 24.0, height: secondaryHeight)))));

        // If [ThemeData.useMaterial3] is true, the default title alignment is
        // [ListTileTitleAlignment.threeLine], which positions the leading and
        // trailing widgets center vertically in the tile if the [ListTile.isThreeLine]
        // property is false.
        tester.PumpWidget(BuildFrame());
        double radioHeight = tester.GetSize(Find.ByType<Radio<bool>>()).Height;
        double tileHeight = tester.GetSize(Find.ByType<ListTile>()).Height;
        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is ListTile tile && tile.TitleAlignment == null));
        Offset tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        Offset radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        Offset secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile.
        double centerPositionRadio = (tileHeight / 2) - (radioHeight / 2);
        double centerPositionSecondary = (tileHeight / 2) - (secondaryHeight / 2);
        Assert.Equal(centerPositionRadio, radioOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.threeLine] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.ThreeLine));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.ThreeLine));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile,
        // If the [ListTile.isThreeLine] property is false.
        Assert.Equal(centerPositionRadio, radioOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.titleHeight] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.TitleHeight));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.TitleHeight));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        Assert.Equal((tileHeight - radioHeight) / 2, radioOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.top] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Top));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Top));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are placed minVerticalPadding below
        // the top of the title widget. The default for material 3 is 8.0.
        double topPosition = minVerticalPadding;
        Assert.Equal(topPosition, radioOffset.Dy - tileOffset.Dy);
        Assert.Equal(topPosition, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.center] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Center));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Center));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile.
        Assert.Equal(centerPositionRadio, radioOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.bottom] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Bottom));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Bottom));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are placed minVerticalPadding above
        // the bottom of the subtitle widget.
        double bottomPositionRadio = tileHeight - minVerticalPadding - radioHeight;
        double bottomPositionSecondary = tileHeight - minVerticalPadding - secondaryHeight;
        Assert.Equal(bottomPositionRadio, radioOffset.Dy - tileOffset.Dy);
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
                    child: new RadioListTile<bool>(
                        titleAlignment: titleAlignment,
                        controlAffinity: ListTileControlAffinity.Leading,
                        title: new SizedBox(width: 20.0, height: titleHeight),
                        subtitle: new SizedBox(width: 20.0, height: subtitleHeight),
                        secondary: new SizedBox(key: secondaryKey, width: 24.0, height: secondaryHeight),
                        value: true,
                        groupValue: true,
                        onChanged: newValue => { }))));

        // If [ThemeData.useMaterial3] is true, the default title alignment is
        // [ListTileTitleAlignment.threeLine], which positions the leading and
        // trailing widgets center vertically in the tile if the [ListTile.isThreeLine]
        // property is false.
        tester.PumpWidget(BuildFrame());
        double tileHeight = tester.GetSize(Find.ByType<ListTile>()).Height;
        double radioHeight = tester.GetSize(Find.ByType<Radio<bool>>()).Height;
        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is ListTile tile && tile.TitleAlignment == null));
        Offset tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        Offset radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        Offset secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile.
        double centerPositionOffsetRadio = (tileHeight / 2) - (radioHeight / 2);
        double centerPositionOffsetSecondary = (tileHeight / 2) - (secondaryHeight / 2);
        Assert.Equal(centerPositionOffsetRadio, radioOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionOffsetSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.threeLine] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.ThreeLine));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.ThreeLine));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile,
        // If the [ListTile.isThreeLine] property is false.
        Assert.Equal(centerPositionOffsetRadio, radioOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionOffsetSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.titleHeight] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.TitleHeight));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.TitleHeight));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are positioned 16.0 pixels below the
        // top of the title widget.
        const double titlePosition = 16.0;
        Assert.Equal(titlePosition, radioOffset.Dy - tileOffset.Dy);
        Assert.Equal(titlePosition, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.top] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Top));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Top));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are placed minVerticalPadding below
        // the top of the title widget.
        double topPosition = verticalPadding;
        Assert.Equal(topPosition, radioOffset.Dy - tileOffset.Dy);
        Assert.Equal(topPosition, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.center] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Center));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Center));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are centered vertically in the tile.
        Assert.Equal(centerPositionOffsetRadio, radioOffset.Dy - tileOffset.Dy);
        Assert.Equal(centerPositionOffsetSecondary, secondaryOffset.Dy - tileOffset.Dy);

        // Test [ListTileTitleAlignment.bottom] alignment.
        tester.PumpWidget(BuildFrame(titleAlignment: ListTileTitleAlignment.Bottom));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is ListTile tile && tile.TitleAlignment == ListTileTitleAlignment.Bottom));
        tileOffset = tester.GetTopLeft(Find.ByType<ListTile>());
        radioOffset = tester.GetTopLeft(Find.ByType<Radio<bool>>());
        secondaryOffset = tester.GetTopRight(Find.ByKey(secondaryKey));

        // Leading and trailing widgets are placed minVerticalPadding above
        // the bottom of the subtitle widget.
        double bottomPositionRadio = tileHeight - verticalPadding - radioHeight;
        double bottomPositionSecondary = tileHeight - verticalPadding - secondaryHeight;
        Assert.Equal(bottomPositionRadio, radioOffset.Dy - tileOffset.Dy);
        Assert.Equal(bottomPositionSecondary, secondaryOffset.Dy - tileOffset.Dy);
    }

    [Fact(DisplayName = "RadioListTile respects radioBackgroundColor in enabled/disabled states")]
    public void RadioListTileRespectsRadioBackgroundColorInEnabledDisabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeEnabledBackgroundColor = new Color(0xFF000001);
        var activeDisabledBackgroundColor = new Color(0xFF000002);
        var inactiveEnabledBackgroundColor = new Color(0xFF000003);
        var inactiveDisabledBackgroundColor = new Color(0xFF000004);

        Color GetBackgroundColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activeDisabledBackgroundColor;
                }

                return inactiveDisabledBackgroundColor;
            }

            if (states.Contains(WidgetState.Selected))
            {
                return activeEnabledBackgroundColor;
            }

            return inactiveEnabledBackgroundColor;
        }

        WidgetStateColor backgroundColor = WidgetStateColor.ResolveWith(GetBackgroundColor);

        int? groupValue = 0;
        Widget BuildApp(bool enabled) => BuildWrap(
            child: new StatefulBuilder(
                builder: (context, setState) => new RadioGroup<int?>(
                    groupValue: groupValue,
                    onChanged: newValue => setState(() => groupValue = newValue),
                    child: new RadioListTile<int?>(
                        value: 0,
                        radioBackgroundColor: backgroundColor,
                        enabled: enabled))));

        tester.PumpWidget(BuildApp(enabled: true));

        // Selected and enabled.
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints.Rect().Circle(color: activeEnabledBackgroundColor));

        // Check when the radio isn't selected.
        groupValue = 1;
        tester.PumpWidget(BuildApp(enabled: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints.Rect().Circle(color: inactiveEnabledBackgroundColor));

        // Check when the radio is selected, but disabled.
        groupValue = 0;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints.Rect().Circle(color: activeDisabledBackgroundColor));

        // Check when the radio is unselected and disabled.
        groupValue = 1;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints.Rect().Circle(color: inactiveDisabledBackgroundColor));
    }

    [Fact(DisplayName = "RadioListTile respects radioBackgroundColor in hovered state")]
    public void RadioListTileRespectsRadioBackgroundColorInHoveredState()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredBackgroundColor = new Color(0xFF000001);

        var theme = new ThemeData();

        Color GetBackgroundColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredBackgroundColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor backgroundColor = WidgetStateColor.ResolveWith(GetBackgroundColor);

        const int groupValue = 0;
        Widget BuildApp() => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new RadioGroup<int?>(
                    groupValue: groupValue,
                    onChanged: newValue => { },
                    child: new RadioListTile<int?>(value: 0, radioBackgroundColor: backgroundColor))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Radio<int?>>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<int?>>())),
            PaintPattern.Paints.Rect().Circle().Circle(color: hoveredBackgroundColor));
    }

    [Fact(DisplayName = "radioSide is passed to the Radio")]
    public void RadioSideIsPassedToTheRadio()
    {
        using FrameworkDartTester tester = CreateTester();
        var side = new BorderSide(color: MaterialColors.Red, width: 3.0);
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(child: new RadioListTile<bool>(value: true, radioSide: side)))));

        Radio<bool> radio = tester.Widget<Radio<bool>>(Find.ByType<Radio<bool>>());
        Assert.Equal(side, radio.Side);
    }

    [Fact(DisplayName = "radioInnerRadius is passed to the Radio")]
    public void RadioInnerRadiusIsPassedToTheRadio()
    {
        using FrameworkDartTester tester = CreateTester();
        WidgetStateProperty<double?> innerRadius = WidgetStateProperty<double?>.All(6);
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Center(child: new RadioListTile<bool>(value: true, radioInnerRadius: innerRadius)))));

        Radio<bool> radio = tester.Widget<Radio<bool>>(Find.ByType<Radio<bool>>());
        Assert.Equal(innerRadius, radio.InnerRadius);
    }

    [Fact(DisplayName = "RadioListTile does not crash at zero area")]
    public void RadioListTileDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new Center(child: SizedBox.Shrink(child: new RadioListTile<bool>(value: true))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<RadioListTile<bool>>()));
    }

    [Fact(DisplayName = "RadioListTile horizontalTitleGap = 0.0")]
    public void RadioListTileHorizontalTitleGap00()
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
                            child: new RadioListTile<int?>(
                                controlAffinity: ListTileControlAffinity.Leading,
                                horizontalTitleGap: widgetHorizontalTitleGap,
                                value: 1,
                                title: new Text("title")))))));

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

    [Fact(DisplayName = "RadioListTile horizontalTitleGap = (default) && ListTile minLeadingWidth = (default)")]
    public void RadioListTileHorizontalTitleGapDefaultListTileMinLeadingWidthDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection) => new MaterialApp(
            home: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new RadioListTile<int?>(
                            controlAffinity: ListTileControlAffinity.Leading,
                            value: 1,
                            title: new Text("title"))))));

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

    [Fact(DisplayName = "RadioListTile horizontalTitleGap with visualDensity")]
    public void RadioListTileHorizontalTitleGapWithVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(double? horizontalTitleGap = null, VisualDensity? visualDensity = null) => new MaterialApp(
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new RadioListTile<int?>(
                            controlAffinity: ListTileControlAffinity.Leading,
                            visualDensity: visualDensity,
                            horizontalTitleGap: horizontalTitleGap,
                            value: 1,
                            title: new Text("title"))))));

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

    [Fact(DisplayName = "RadioListTile minVerticalPadding = 80.0 Material 3")]
    public void RadioListTileMinVerticalPadding800Material3()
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
                            child: new RadioListTile<int?>(
                                minVerticalPadding: widgetMinVerticalPadding,
                                value: 1,
                                title: new Text("title")))))));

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

    [Fact(DisplayName = "RadioListTile minVerticalPadding = 80.0 Material 2")]
    public void RadioListTileMinVerticalPadding800Material2()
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
                            child: new RadioListTile<int?>(
                                minVerticalPadding: widgetMinVerticalPadding,
                                value: 1,
                                title: new Text("title")))))));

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

    [Fact(DisplayName = "RadioListTile minLeadingWidth = 60.0")]
    public void RadioListTileMinLeadingWidth600()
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
                            child: new RadioListTile<int?>(
                                controlAffinity: ListTileControlAffinity.Leading,
                                minLeadingWidth: widgetMinLeadingWidth,
                                value: 1,
                                title: new Text("title")))))));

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

    [Fact(DisplayName = "RadioListTile minTileHeight")]
    public void RadioListTileMinTileHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(TextDirection textDirection, double? minTileHeight = null) => new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: textDirection,
                child: new Material.Material(
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new RadioListTile<int?>(value: 1, minTileHeight: minTileHeight)))));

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
