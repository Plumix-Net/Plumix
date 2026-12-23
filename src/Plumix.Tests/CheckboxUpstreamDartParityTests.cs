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

// Dart parity source: material_ui/test/checkbox_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class CheckboxUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly ThemeData ThemeValue = new ThemeData();

    [Fact(DisplayName = "Checkbox size is configurable by ThemeData.materialTapTargetSize")]
    public void CheckboxSizeIsConfigurableByThemeDataMaterialTapTargetSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Theme(
            data: ThemeValue with { MaterialTapTargetSize = MaterialTapTargetSize.Padded },
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(
                    child: new Center(child: new Checkbox(value: true, onChanged: newValue => { }))))));

        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(Find.ByType<Checkbox>()));

        tester.PumpWidget(new Theme(
            data: ThemeValue with { MaterialTapTargetSize = MaterialTapTargetSize.ShrinkWrap },
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(
                    child: new Center(child: new Checkbox(value: true, onChanged: newValue => { }))))));

        Assert.Equal(new Size(40.0, 40.0), tester.GetSize(Find.ByType<Checkbox>()));
    }

    [Fact(DisplayName = "Checkbox semantics")]
    public void CheckboxSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(child: new Checkbox(value: false, onChanged: b => { }))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<Focus>().Last),
            MatchesSemantics(
                hasCheckedState: true,
                hasEnabledState: true,
                isEnabled: true,
                hasTapAction: true,
                hasFocusAction: true,
                isFocusable: true));

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(child: new Checkbox(value: true, onChanged: b => { }))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<Focus>().Last),
            MatchesSemantics(
                hasCheckedState: true,
                hasEnabledState: true,
                isChecked: true,
                isEnabled: true,
                hasTapAction: true,
                hasFocusAction: true,
                isFocusable: true));

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(child: new Checkbox(value: false, onChanged: null))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<Checkbox>()),
            MatchesSemantics(
                hasCheckedState: true,
                hasEnabledState: true,
                // isFocusable is delayed by 1 frame.
                isFocusable: true,
                hasFocusAction: true));

        tester.Pump();
        // isFocusable should be false now after the 1 frame delay.
        ExpectSemantics(
            tester.GetSemantics(Find.ByType<Checkbox>()),
            MatchesSemantics(hasCheckedState: true, hasEnabledState: true));

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(child: new Checkbox(value: true, onChanged: null))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<Checkbox>()),
            MatchesSemantics(hasCheckedState: true, hasEnabledState: true, isChecked: true));

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(child: new Checkbox(value: null, tristate: true, onChanged: null))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<Checkbox>()),
            MatchesSemantics(hasCheckedState: true, hasEnabledState: true, isCheckStateMixed: true));

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(child: new Checkbox(value: true, tristate: true, onChanged: null))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<Checkbox>()),
            MatchesSemantics(hasCheckedState: true, hasEnabledState: true, isChecked: true));

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(child: new Checkbox(value: false, tristate: true, onChanged: null))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<Checkbox>()),
            MatchesSemantics(hasCheckedState: true, hasEnabledState: true));

        // Check if semanticLabel is there.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Theme(
                data: ThemeValue,
                child: new Material.Material(
                    child: new Checkbox(semanticLabel: "checkbox", value: true, onChanged: b => { })))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<Focus>().Last),
            MatchesSemantics(
                label: "checkbox",
                textDirection: TextDirection.Ltr,
                hasCheckedState: true,
                hasEnabledState: true,
                isChecked: true,
                isEnabled: true,
                hasTapAction: true,
                hasFocusAction: true,
                isFocusable: true));
        handle.Dispose();
    }

    [Fact(DisplayName = "Can wrap Checkbox with Semantics")]
    public void CanWrapCheckboxWithSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(
                child: new Semantics(
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    child: new Checkbox(value: false, onChanged: b => { })))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<Focus>().Last),
            MatchesSemantics(
                label: "foo",
                textDirection: TextDirection.Ltr,
                hasCheckedState: true,
                hasEnabledState: true,
                isEnabled: true,
                hasTapAction: true,
                hasFocusAction: true,
                isFocusable: true));
        handle.Dispose();
    }

    [Fact(DisplayName = "Checkbox tristate: true")]
    public void CheckboxTristateTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? checkBoxValue = null;

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => new Checkbox(
                        tristate: true,
                        value: checkBoxValue,
                        onChanged: value => setState(() => checkBoxValue = value))))));

        Assert.Null(tester.Widget<Checkbox>(Find.ByType<Checkbox>()).Value);

        tester.Tap(Find.ByType<Checkbox>());
        tester.PumpAndSettle();
        Assert.False(checkBoxValue);

        tester.Tap(Find.ByType<Checkbox>());
        tester.PumpAndSettle();
        Assert.True(checkBoxValue);

        tester.Tap(Find.ByType<Checkbox>());
        tester.PumpAndSettle();
        Assert.Null(checkBoxValue);

        checkBoxValue = true;
        tester.PumpAndSettle();
        Assert.True(checkBoxValue);

        checkBoxValue = null;
        tester.PumpAndSettle();
        Assert.Null(checkBoxValue);
    }

    [Fact(DisplayName = "has semantics for tristate")]
    public void HasSemanticsForTristate()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(
                child: new Checkbox(tristate: true, value: null, onChanged: newValue => { }))));

        Assert.Equal(
            1,
            semantics.NodesWith(
                flags: SemanticsFlags.HasCheckedState | SemanticsFlags.HasEnabledState | SemanticsFlags.IsEnabled
                    | SemanticsFlags.IsFocusable
                    | SemanticsFlags.IsCheckStateMixed,
                actions: SemanticsActions.Tap | SemanticsActions.Focus).Count);

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(
                child: new Checkbox(tristate: true, value: true, onChanged: newValue => { }))));

        Assert.Equal(
            1,
            semantics.NodesWith(
                flags: SemanticsFlags.HasCheckedState | SemanticsFlags.HasEnabledState | SemanticsFlags.IsEnabled
                    | SemanticsFlags.IsChecked
                    | SemanticsFlags.IsFocusable,
                actions: SemanticsActions.Tap | SemanticsActions.Focus).Count);

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(
                child: new Checkbox(tristate: true, value: false, onChanged: newValue => { }))));

        Assert.Equal(
            1,
            semantics.NodesWith(
                flags: SemanticsFlags.HasCheckedState | SemanticsFlags.HasEnabledState | SemanticsFlags.IsEnabled
                    | SemanticsFlags.IsFocusable,
                actions: SemanticsActions.Tap | SemanticsActions.Focus).Count);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "has semantic events")]
    public void HasSemanticEvents()
    {
        using FrameworkDartTester tester = CreateTester();
        object? semanticEvent = null;
        bool? checkboxValue = false;
        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            message => semanticEvent = message);
        var semanticsTester = new SemanticsTester(tester);

        tester.PumpWidget(new Theme(
            data: ThemeValue,
            child: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) => new Checkbox(
                        value: checkboxValue,
                        onChanged: value => setState(() => checkboxValue = value))))));

        tester.Tap(Find.ByType<Checkbox>());
        RenderObject @object = tester.FirstRenderObject<RenderObject>(Find.ByType<Checkbox>());

        Assert.True(checkboxValue);
        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["type"] = "tap",
                ["nodeId"] = @object.DebugSemantics!.Id,
                ["data"] = new Dictionary<string, object?>(),
            },
            semanticEvent);
        Assert.True(@object.DebugSemantics!.GetSemanticsData().HasAction(SemanticsActions.Tap));

        tester.Binding.SetMockDecodedMessageHandler(
            SystemChannels.Accessibility,
            null);
        semanticsTester.Dispose();
    }

    [Fact(DisplayName = "Material2 - Checkbox tristate rendering, programmatic transitions")]
    public void Material2CheckboxTristateRenderingProgrammaticTransitions()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        Widget BuildFrame(bool? checkboxValue) => new Theme(
            data: theme,
            child: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) =>
                        new Checkbox(tristate: true, value: checkboxValue, onChanged: value => { }))));

        RenderBox GetCheckboxRenderer() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        tester.PumpWidget(BuildFrame(false));
        tester.PumpAndSettle();
        // paint transparent border
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: MaterialColors.Transparent));
        // null is rendered as a line (a "dash")
        PaintAssert.DoesNotPaint(GetCheckboxRenderer(), PaintPattern.Paints.Line());
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.DRRect()); // empty checkbox

        tester.PumpWidget(BuildFrame(true));
        tester.PumpAndSettle();
        // checkmark is rendered as a path
        PaintAssert.Paints(
            GetCheckboxRenderer(),
            PaintPattern.Paints.RRect(color: theme.ColorScheme.Secondary).Path(color: new Color(0xFFFFFFFF)));

        tester.PumpWidget(BuildFrame(false));
        tester.PumpAndSettle();
        // paint transparent border
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: MaterialColors.Transparent));
        // null is rendered as a line (a "dash")
        PaintAssert.DoesNotPaint(GetCheckboxRenderer(), PaintPattern.Paints.Line());
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.DRRect()); // empty checkbox

        tester.PumpWidget(BuildFrame(null));
        tester.PumpAndSettle();
        // null is rendered as a line (a "dash")
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.Line());

        tester.PumpWidget(BuildFrame(true));
        tester.PumpAndSettle();
        // checkmark is rendered as a path
        PaintAssert.Paints(
            GetCheckboxRenderer(),
            PaintPattern.Paints.RRect(color: theme.ColorScheme.Secondary).Path(color: new Color(0xFFFFFFFF)));

        tester.PumpWidget(BuildFrame(null));
        tester.PumpAndSettle();
        // null is rendered as a line (a "dash")
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.Line());
    }

    [Fact(DisplayName = "Material3 - Checkbox tristate rendering, programmatic transitions")]
    public void Material3CheckboxTristateRenderingProgrammaticTransitions()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        Widget BuildFrame(bool? checkboxValue) => new Theme(
            data: theme,
            child: new Material.Material(
                child: new StatefulBuilder(
                    builder: (context, setState) =>
                        new Checkbox(tristate: true, value: checkboxValue, onChanged: value => { }))));

        RenderBox GetCheckboxRenderer() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        tester.PumpWidget(BuildFrame(false));
        tester.PumpAndSettle();
        // paint transparent border
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: MaterialColors.Transparent));
        // null is rendered as a line (a "dash")
        PaintAssert.DoesNotPaint(GetCheckboxRenderer(), PaintPattern.Paints.Line());
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.DRRect()); // empty checkbox

        tester.PumpWidget(BuildFrame(true));
        tester.PumpAndSettle();
        // checkmark is rendered as a path
        PaintAssert.Paints(
            GetCheckboxRenderer(),
            PaintPattern.Paints.RRect(color: theme.ColorScheme.Primary).Path(color: theme.ColorScheme.OnPrimary));

        tester.PumpWidget(BuildFrame(false));
        tester.PumpAndSettle();
        // paint transparent border
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: MaterialColors.Transparent));
        // null is rendered as a line (a "dash")
        PaintAssert.DoesNotPaint(GetCheckboxRenderer(), PaintPattern.Paints.Line());
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.DRRect()); // empty checkbox

        tester.PumpWidget(BuildFrame(null));
        tester.PumpAndSettle();
        // null is rendered as a line (a "dash")
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.Line());

        tester.PumpWidget(BuildFrame(true));
        tester.PumpAndSettle();
        // checkmark is rendered as a path
        PaintAssert.Paints(
            GetCheckboxRenderer(),
            PaintPattern.Paints.RRect(color: theme.ColorScheme.Primary).Path(color: theme.ColorScheme.OnPrimary));

        tester.PumpWidget(BuildFrame(null));
        tester.PumpAndSettle();
        // null is rendered as a line (a "dash")
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.Line());
    }

    [Fact(DisplayName = "Material2 - Checkbox color rendering")]
    public void Material2CheckboxColorRendering()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        var borderColor = new Color(0xff2196f3);
        var checkColor = new Color(0xffFFFFFF);
        Color activeColor = null!;

        Widget BuildFrame(Color? activeColor = null, Color? checkColor = null, ThemeData? themeData = null) =>
            new Material.Material(
            child: new Theme(
                data: themeData ?? theme,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Checkbox(
                        value: true,
                        activeColor: activeColor,
                        checkColor: checkColor,
                        onChanged: value => { }))));

        RenderBox GetCheckboxRenderer() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        tester.PumpWidget(BuildFrame(checkColor: checkColor));
        tester.PumpAndSettle();
        // paints's color is 0xFFFFFFFF (default color)
        PaintAssert.Paints(
            GetCheckboxRenderer(),
            PaintPattern.Paints.RRect(color: borderColor).Path(color: checkColor));

        checkColor = new Color(0xFF000000);

        tester.PumpWidget(BuildFrame(checkColor: checkColor));
        tester.PumpAndSettle();
        // paints's color is 0xFF000000 (params)
        PaintAssert.Paints(
            GetCheckboxRenderer(),
            PaintPattern.Paints.RRect(color: borderColor).Path(color: checkColor));

        activeColor = new Color(0xFF00FF00);

        ColorScheme colorScheme = ColorScheme.Light().CopyWith(secondary: activeColor);
        theme = theme.CopyWith(colorScheme: colorScheme);
        tester.PumpWidget(BuildFrame(themeData: theme));
        tester.PumpAndSettle();
        // paints's color is 0xFF00FF00 (theme)
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeColor));

        activeColor = new Color(0xFF000000);

        tester.PumpWidget(BuildFrame(activeColor: activeColor));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeColor));
    }

    [Fact(DisplayName = "Material3 - Checkbox color rendering")]
    public void Material3CheckboxColorRendering()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        var borderColor = new Color(0xFF6750A4);
        var checkColor = new Color(0xffFFFFFF);
        Color activeColor = null!;

        Widget BuildFrame(Color? activeColor = null, Color? checkColor = null, ThemeData? themeData = null) =>
            new Material.Material(
            child: new Theme(
                data: themeData ?? theme,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Checkbox(
                        value: true,
                        activeColor: activeColor,
                        checkColor: checkColor,
                        onChanged: value => { }))));

        RenderBox GetCheckboxRenderer() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        tester.PumpWidget(BuildFrame(checkColor: checkColor));
        tester.PumpAndSettle();
        // paints's color is 0xFFFFFFFF (default color)
        PaintAssert.Paints(
            GetCheckboxRenderer(),
            PaintPattern.Paints.RRect(color: borderColor).Path(color: checkColor));

        checkColor = new Color(0xFF000000);

        tester.PumpWidget(BuildFrame(checkColor: checkColor));
        tester.PumpAndSettle();
        // paints's color is 0xFF000000 (params)
        PaintAssert.Paints(
            GetCheckboxRenderer(),
            PaintPattern.Paints.RRect(color: borderColor).Path(color: checkColor));

        activeColor = new Color(0xFF00FF00);

        ColorScheme colorScheme = ColorScheme.Light().CopyWith(primary: activeColor);
        theme = theme.CopyWith(colorScheme: colorScheme);
        tester.PumpWidget(BuildFrame(themeData: theme));
        tester.PumpAndSettle();
        // paints's color is 0xFF00FF00 (theme)
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeColor));

        activeColor = new Color(0xFF000000);

        tester.PumpWidget(BuildFrame(activeColor: activeColor));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeColor));
    }

    [Fact(DisplayName = "Material2 - Checkbox is focusable and has correct focus color")]
    public void Material2CheckboxIsFocusableAndHasCorrectFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Checkbox");
        AddTearDown(() => focusNode.Dispose());
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool? value = true;
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Checkbox(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                            focusColor: MaterialColors.Orange[500],
                            autofocus: true,
                            focusNode: focusNode)))));

        tester.PumpWidget(BuildApp());

        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Orange[500])
                .RRect(color: new Color(0xff2196f3))
                .Path(color: MaterialColors.White));

        // Check the false value.
        value = false;
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Orange[500])
                .DRRect(
                    color: new Color(0x8a000000),
                    outer: RRect.FromLTRBR(15.0, 15.0, 33.0, 33.0, Radius.Circular(1.0)),
                    inner: RRect.FromLTRBR(17.0, 17.0, 31.0, 31.0, Radius.Zero)));

        // Check what happens when disabled.
        value = false;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        Assert.False(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.DRRect(
                color: new Color(0x61000000),
                outer: RRect.FromLTRBR(15.0, 15.0, 33.0, 33.0, Radius.Circular(1.0)),
                inner: RRect.FromLTRBR(17.0, 17.0, 31.0, 31.0, Radius.Zero)));
    }

    [Fact(DisplayName = "Material3 - Checkbox is focusable and has correct focus color")]
    public void Material3CheckboxIsFocusableAndHasCorrectFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Checkbox");
        AddTearDown(() => focusNode.Dispose());
        var theme = new ThemeData();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool? value = true;
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Checkbox(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                            focusColor: MaterialColors.Orange[500],
                            autofocus: true,
                            focusNode: focusNode)))));

        tester.PumpWidget(BuildApp());

        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Orange[500])
                .RRect(color: theme.ColorScheme.Primary)
                .Path(color: theme.ColorScheme.OnPrimary));

        // Check the false value.
        value = false;
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Orange[500])
                .DRRect(
                    color: theme.ColorScheme.OnSurface,
                    outer: RRect.FromLTRBR(15.0, 15.0, 33.0, 33.0, Radius.Circular(2.0)),
                    inner: RRect.FromLTRBR(17.0, 17.0, 31.0, 31.0, Radius.Zero)));

        // Check what happens when disabled.
        value = false;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        Assert.False(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.DRRect(
                color: theme.ColorScheme.OnSurface.WithOpacity(0.38),
                outer: RRect.FromLTRBR(15.0, 15.0, 33.0, 33.0, Radius.Circular(2.0)),
                inner: RRect.FromLTRBR(17.0, 17.0, 31.0, 31.0, Radius.Zero)));
    }

    [Fact(DisplayName = "Checkbox with splash radius set")]
    public void CheckboxWithSplashRadiusSet()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        const double splashRadius = 30;
        Widget BuildApp() => new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Checkbox(
                            value: false,
                            onChanged: newValue => { },
                            focusColor: MaterialColors.Orange[500],
                            autofocus: true,
                            splashRadius: splashRadius)))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: MaterialColors.Orange[500], radius: splashRadius));
    }

    [Fact(DisplayName = "Checkbox starts the splash in center, even when tap is on the corner")]
    public void CheckboxStartsTheSplashInCenterEvenWhenTapIsOnTheCorner()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp() => new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Checkbox(value: false, onChanged: newValue => { })))));

        tester.PumpWidget(BuildApp());
        Offset checkboxTopLeftGlobal = tester.GetTopLeft(Find.ByType<Checkbox>());
        Offset checkboxCenterGlobal = tester.GetCenter(Find.ByType<Checkbox>());
        Offset checkboxCenterLocal = checkboxCenterGlobal - checkboxTopLeftGlobal;
        TestGesture gesture = tester.StartGesture(checkboxTopLeftGlobal, PointerDeviceKind.Touch);
        tester.Pump();
        // Wait for the splash to be drawn, but not long enough for it to animate towards the center, since
        // we want to catch it in its starting position.
        tester.Pump(TimeSpan.FromMilliseconds(1));
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(x: checkboxCenterLocal.Dx, y: checkboxCenterLocal.Dy));

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Material2 - Checkbox can be hovered and has correct hover color")]
    public void Material2CheckboxCanBeHoveredAndHasCorrectHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool? value = true;
        var theme = new ThemeData(useMaterial3: false);
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Checkbox(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                            hoverColor: MaterialColors.Orange[500])))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .RRect(color: new Color(0xff2196f3))
                .Path(color: new Color(0xffffffff), style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Orange[500])
                .RRect(color: new Color(0xff2196f3))
                .Path(color: new Color(0xffffffff), style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // Check what happens when disabled.
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .RRect(color: new Color(0x61000000))
                .Path(color: new Color(0xffffffff), style: PaintingStyle.Stroke, strokeWidth: 2.0));
    }

    [Fact(DisplayName = "Material3 - Checkbox can be hovered and has correct hover color")]
    public void Material3CheckboxCanBeHoveredAndHasCorrectHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool? value = true;
        var theme = new ThemeData();
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Checkbox(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                            hoverColor: MaterialColors.Orange[500])))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .RRect(color: new Color(0xff6750a4))
                .Path(color: theme.ColorScheme.OnPrimary, style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Orange[500])
                .RRect(color: new Color(0xff6750a4))
                .Path(color: theme.ColorScheme.OnPrimary, style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // Check what happens when disabled.
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .RRect(color: theme.ColorScheme.OnSurface.WithOpacity(0.38))
                .Path(color: theme.ColorScheme.Surface, style: PaintingStyle.Stroke, strokeWidth: 2.0));
    }

    [Fact(DisplayName = "Checkbox can be toggled by keyboard shortcuts")]
    public void CheckboxCanBeToggledByKeyboardShortcuts()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool? value = true;
        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Checkbox(
                            value: value,
                            onChanged: enabled ? newValue => setState(() => value = newValue) : null,
                            focusColor: MaterialColors.Orange[500],
                            autofocus: true)))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.PumpAndSettle();
        // On web, checkboxes don't respond to the enter key.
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

    [Fact(DisplayName = "Material3 - Checkbox visual density cannot be overridden by ThemeData.visualDensity")]
    public void Material3CheckboxVisualDensityCannotBeOverriddenByThemeDataVisualDensity()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        Widget BuildCheckbox() => new MaterialApp(
            theme: ThemeValue with { VisualDensity = VisualDensity.Compact },
            home: new Material.Material(
                child: new Center(child: new Checkbox(key: key, value: true, onChanged: value => { }))));

        tester.PumpWidget(BuildCheckbox());
        tester.PumpAndSettle();
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(key));
        Assert.Equal(new Size(48, 48), box.Size);
    }

    [Theory(
        DisplayName = "Material3 - Checkbox with MaterialTapTargetSize.padded meets Material Guidelines on "
            + "desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void Material3CheckboxWithMaterialTapTargetSizePaddedMeetsMaterialGuidelinesOnDeskto(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        Widget BuldCheckbox() => new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(
                    child: new Checkbox(
                        key: key,
                        materialTapTargetSize: MaterialTapTargetSize.Padded,
                        value: true,
                        onChanged: value => { }))));

        tester.PumpWidget(BuldCheckbox());
        tester.PumpAndSettle();
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(key));
        Assert.Equal(new Size(48, 48), box.Size);
    }

    [Fact(DisplayName = "Checkbox responds to density changes")]
    public void CheckboxRespondsToDensityChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        void BuildTest(VisualDensity? visualDensity = null) => tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(
                    child: new Checkbox(
                        visualDensity: visualDensity,
                        key: key,
                        onChanged: value => { },
                        value: true)))));

        // Test the default visual density.
        BuildTest();
        tester.PumpAndSettle();
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(key));
        Assert.Equal(new Size(48, 48), box.Size);

        BuildTest(visualDensity: VisualDensity.Standard);
        tester.PumpAndSettle();
        Assert.Equal(new Size(48, 48), box.Size);

        BuildTest(visualDensity: VisualDensity.Compact);
        tester.PumpAndSettle();
        Assert.Equal(new Size(40, 40), box.Size);

        BuildTest(visualDensity: new VisualDensity(horizontal: 3.0, vertical: 3.0));
        tester.PumpAndSettle();
        Assert.Equal(new Size(60, 60), box.Size);

        BuildTest(visualDensity: new VisualDensity(horizontal: -3.0, vertical: -3.0));
        tester.PumpAndSettle();
        Assert.Equal(new Size(36, 36), box.Size);

        BuildTest(visualDensity: new VisualDensity(horizontal: 3.0, vertical: -3.0));
        tester.PumpAndSettle();
        Assert.Equal(new Size(60, 36), box.Size);
    }

    [Fact(DisplayName = "Checkbox stops hover animation when removed from the tree.")]
    public void CheckboxStopsHoverAnimationWhenRemovedFromTheTree()
    {
        using FrameworkDartTester tester = CreateTester();
        var checkboxKey = new ValueKey<string>("checkbox");
        bool? checkboxVal = true;

        tester.PumpWidget(new Theme(
            data: new ThemeData(materialTapTargetSize: MaterialTapTargetSize.Padded),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(
                    child: new Center(
                        child: new StatefulBuilder(
                            builder: (_, setState) => new Checkbox(
                                key: checkboxKey,
                                value: checkboxVal,
                                onChanged: newValue => setState(() => checkboxVal = newValue))))))));

        Finds.OneWidget(Find.ByKey(checkboxKey));
        Offset checkboxCenter = tester.GetCenter(Find.ByKey(checkboxKey));
        TestGesture testGesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        testGesture.MoveTo(checkboxCenter);

        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromMilliseconds(25)); // hover animation duration is 50 ms. It is half-way.

        tester.PumpWidget(new Theme(
            data: new ThemeData(materialTapTargetSize: MaterialTapTargetSize.Padded),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(child: new Center(child: new Container())))));

        // Hover animation should not trigger an exception when the checkbox is removed
        // before the hover animation should complete.
        Assert.Null(tester.TakeException());

        testGesture.RemovePointer();
    }

    [DebugOnlyFact(DisplayName = "Checkbox changes mouse cursor when hovered")]
    public void CheckboxChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Test Checkbox() constructor
        tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new Scaffold(
                body: new Align(
                    alignment: Alignment.TopLeft,
                    child: new Material.Material(
                        child: new MouseRegion(
                            cursor: SystemMouseCursors.Forbidden,
                            child: new Checkbox(
                                mouseCursor: SystemMouseCursors.Text,
                                value: true,
                                onChanged: _ => { })))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<Checkbox>()));

        tester.Pump();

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
                            child: new Checkbox(value: true, onChanged: _ => { })))))));

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));

        // Test default cursor when disabled
        tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new Scaffold(
                body: new Align(
                    alignment: Alignment.TopLeft,
                    child: new Material.Material(
                        child: new MouseRegion(
                            cursor: SystemMouseCursors.Forbidden,
                            child: new Checkbox(value: true, onChanged: null)))))));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        // Test cursor when tristate
        tester.PumpWidget(new MaterialApp(
            theme: ThemeValue,
            home: new Scaffold(
                body: new Align(
                    alignment: Alignment.TopLeft,
                    child: new Material.Material(
                        child: new MouseRegion(
                            cursor: SystemMouseCursors.Forbidden,
                            child: new Checkbox(
                                value: null,
                                tristate: true,
                                onChanged: null,
                                mouseCursor: new SelectedGrabMouseCursor())))))));

        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor(gesture));

        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Checkbox fill color resolves in enabled/disabled states")]
    public void CheckboxFillColorResolvesInEnabledDisabledStates()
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

        Widget BuildFrame(bool enabled) => new Material.Material(
            child: new Theme(
                data: ThemeValue,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Checkbox(
                        value: true,
                        fillColor: fillColor,
                        onChanged: enabled ? value => { } : null))));

        RenderBox GetCheckboxRenderer() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        tester.PumpWidget(BuildFrame(enabled: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeEnabledFillColor));

        tester.PumpWidget(BuildFrame(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeDisabledFillColor));
    }

    [Fact(DisplayName = "Checkbox fill color resolves in hovered/focused states")]
    public void CheckboxFillColorResolvesInHoveredFocusedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "checkbox");
        AddTearDown(() => focusNode.Dispose());

        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredFillColor = new Color(0xFF000001);
        var focusedFillColor = new Color(0xFF000002);

        Color GetFillColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredFillColor;
            }

            if (states.Contains(WidgetState.Focused))
            {
                return focusedFillColor;
            }

            return MaterialColors.Transparent;
        }

        WidgetStateColor fillColor = WidgetStateColor.ResolveWith(GetFillColor);

        Widget BuildFrame() => new Material.Material(
            child: new Theme(
                data: ThemeValue,
                child: new StatefulBuilder(
                    builder: (context, setState) => new Checkbox(
                        focusNode: focusNode,
                        autofocus: true,
                        value: true,
                        fillColor: fillColor,
                        onChanged: value => { }))));

        RenderBox GetCheckboxRenderer() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: focusedFillColor));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: hoveredFillColor));
    }

    [Fact(DisplayName = "Checkbox respects shape and side")]
    public void CheckboxRespectsShapeAndSide()
    {
        using FrameworkDartTester tester = CreateTester();
        var roundedRectangleBorder = new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(5)));

        var side = new BorderSide(width: 4, color: new Color(0xfff44336));

        Widget BuildApp() => new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Checkbox(
                            value: false,
                            onChanged: newValue => { },
                            shape: roundedRectangleBorder,
                            side: side)))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();

        Assert.Equal(roundedRectangleBorder, tester.Widget<Checkbox>(Find.ByType<Checkbox>()).Shape);
        Assert.Equal(side, tester.Widget<Checkbox>(Find.ByType<Checkbox>()).Side);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.DRRect(
                color: new Color(0xfff44336),
                outer: RRect.FromLTRBR(15.0, 15.0, 33.0, 33.0, Radius.Circular(5)),
                inner: RRect.FromLTRBR(19.0, 19.0, 29.0, 29.0, Radius.Circular(1))));
    }

    [Fact(DisplayName = "Material2 - Checkbox default overlay color in active/pressed/focused/hovered states")]
    public void Material2CheckboxDefaultOverlayColorInActivePressedFocusedHoveredStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Checkbox");
        AddTearDown(() => focusNode.Dispose());
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var theme = new ThemeData(useMaterial3: false);
        ColorScheme colors = theme.ColorScheme;
        Widget BuildCheckbox(bool active = false, bool focused = false) => new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Checkbox(focusNode: focusNode, autofocus: focused, value: active, onChanged: _ => { })));

        tester.PumpWidget(BuildCheckbox());
        TestGesture gesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(
                color: theme.UnselectedWidgetColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha)));

        tester.PumpWidget(BuildCheckbox(active: true));
        TestGesture gesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: colors.Secondary.WithAlpha(MaterialSwitchState.RadialReactionAlpha)));

        tester.PumpWidget(new Container()); // reset test
        tester.PumpWidget(BuildCheckbox(focused: true));
        tester.PumpAndSettle();

        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: theme.FocusColor));

        tester.PumpWidget(new Container()); // reset test
        tester.PumpWidget(BuildCheckbox());
        TestGesture gesture3 = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture3.AddPointer();
        gesture3.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: theme.HoverColor));

        // Finish gestures to release resources.
        gesture1.Up();
        gesture2.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Material3 - Checkbox default overlay color in active/pressed/focused/hovered states")]
    public void Material3CheckboxDefaultOverlayColorInActivePressedFocusedHoveredStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Checkbox");
        AddTearDown(() => focusNode.Dispose());
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var theme = new ThemeData();
        ColorScheme colors = theme.ColorScheme;
        Widget BuildCheckbox(bool active = false, bool focused = false) => new MaterialApp(
            theme: theme,
            home: new Scaffold(
                body: new Checkbox(focusNode: focusNode, autofocus: focused, value: active, onChanged: _ => { })));

        tester.PumpWidget(BuildCheckbox());
        TestGesture gesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: colors.Primary.WithOpacity(0.1)));

        tester.PumpWidget(BuildCheckbox(active: true));
        TestGesture gesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: colors.OnSurface.WithOpacity(0.1)));

        tester.PumpWidget(new Container()); // reset test
        tester.PumpWidget(BuildCheckbox(focused: true));
        tester.PumpAndSettle();

        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: colors.OnSurface.WithOpacity(0.1)));

        tester.PumpWidget(new Container()); // reset test
        tester.PumpWidget(BuildCheckbox());
        TestGesture gesture3 = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture3.AddPointer();
        gesture3.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: colors.OnSurface.WithOpacity(0.08)));

        // Finish gestures to release resources.
        gesture1.Up();
        gesture2.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Checkbox overlay color resolves in active/pressed/focused/hovered states")]
    public void CheckboxOverlayColorResolvesInActivePressedFocusedHoveredStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Checkbox");
        AddTearDown(() => focusNode.Dispose());
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var fillColor = new Color(0xFF000000);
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

        Widget BuildCheckbox(bool active = false, bool focused = false, bool useOverlay = true) => new MaterialApp(
            theme: ThemeValue,
            home: new Scaffold(
                body: new Checkbox(
                    focusNode: focusNode,
                    autofocus: focused,
                    value: active,
                    onChanged: _ => { },
                    fillColor: new WidgetStatePropertyAll<Color?>(fillColor),
                    overlayColor: useOverlay ? WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor) : null,
                    hoverColor: hoverColor,
                    focusColor: focusColor,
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

        tester.PumpWidget(new Container()); // reset test
        tester.PumpWidget(BuildCheckbox(focused: true));
        tester.PumpAndSettle();

        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: focusOverlayColor, radius: splashRadius));

        // Start hovering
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

    [Fact(DisplayName = "Tristate Checkbox overlay color resolves in pressed active/inactive states")]
    public void TristateCheckboxOverlayColorResolvesInPressedActiveInactiveStates()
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
        TestGesture gesture = null!;
        bool? value = false;

        Widget BuildTristateCheckbox() => new MaterialApp(
            theme: ThemeValue,
            home: new Scaffold(
                body: new StatefulBuilder(
                    builder: (context, setState) => new Checkbox(
                        value: value,
                        tristate: true,
                        onChanged: v => setState(() => value = v),
                        overlayColor: WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor),
                        splashRadius: splashRadius))));

        // The checkbox is inactive.
        tester.PumpWidget(BuildTristateCheckbox());
        gesture = tester.Press(Find.ByType<Checkbox>());
        tester.PumpAndSettle();

        Assert.False(value);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: inactivePressedOverlayColor, radius: splashRadius));

        // The checkbox is active.
        gesture.Up();
        gesture = tester.Press(Find.ByType<Checkbox>());
        tester.PumpAndSettle();

        Assert.True(value);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: activePressedOverlayColor, radius: splashRadius));

        // The checkbox is active in tri-state.
        gesture.Up();
        gesture = tester.Press(Find.ByType<Checkbox>());
        tester.PumpAndSettle();

        Assert.Null(value);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: activePressedOverlayColor, radius: splashRadius));

        // The checkbox is inactive again.
        gesture.Up();
        gesture = tester.Press(Find.ByType<Checkbox>());
        tester.PumpAndSettle();

        Assert.False(value);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.Circle(color: inactivePressedOverlayColor, radius: splashRadius));

        gesture.Up();
    }

    [Fact(DisplayName = "Do not crash when widget disappears while pointer is down")]
    public void DoNotCrashWhenWidgetDisappearsWhilePointerIsDown()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildCheckbox(bool show) => new MaterialApp(
            theme: ThemeValue,
            home: new Material.Material(
                child: new Center(child: show ? new Checkbox(value: true, onChanged: _ => { }) : new Container())));

        tester.PumpWidget(BuildCheckbox(true));
        Offset center = tester.GetCenter(Find.ByType<Checkbox>());
        // Put a pointer down on the screen.
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump();
        // While the pointer is down, the widget disappears.
        tester.PumpWidget(BuildCheckbox(false));
        Finds.Nothing(Find.ByType<Checkbox>());
        // Release pointer after widget disappeared.
        gesture.Up();
    }

    [Fact(DisplayName = "Checkbox BorderSide side only applies when unselected in M2")]
    public void CheckboxBorderSideSideOnlyAppliesWhenUnselectedInM2()
    {
        using FrameworkDartTester tester = CreateTester();
        var borderColor = new Color(0xfff44336);
        var activeColor = new Color(0xff123456);
        var side = new BorderSide(width: 4, color: borderColor);

        Widget BuildApp(bool? value = null, bool enabled = true) => new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(
                child: new Center(
                    child: new Checkbox(
                        value: value,
                        tristate: value == null,
                        activeColor: activeColor,
                        onChanged: enabled ? newValue => { } : null,
                        side: side))));

        RenderBox GetCheckboxRenderer() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        void ExpectBorder()
        {
            PaintAssert.Paints(
                GetCheckboxRenderer(),
                PaintPattern.Paints.DRRect(
                    color: borderColor,
                    outer: RRect.FromLTRBR(15, 15, 33, 33, Radius.Circular(1)),
                    inner: RRect.FromLTRBR(19, 19, 29, 29, Radius.Zero)));
        }

        // Checkbox is unselected, so the specified BorderSide appears.
        tester.PumpWidget(BuildApp(value: false));
        tester.PumpAndSettle();
        ExpectBorder();

        tester.PumpWidget(BuildApp(value: false, enabled: false));
        tester.PumpAndSettle();
        ExpectBorder();

        // Checkbox is selected/indeterminate, so the specified BorderSide is transparent
        tester.PumpWidget(BuildApp(value: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.DRRect(color: MaterialColors.Transparent));
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeColor)); // checkbox fill

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.DRRect(color: MaterialColors.Transparent));
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeColor)); // checkbox fill
    }

    [Fact(DisplayName = "Material2 - Checkbox WidgetStateBorderSide applies unconditionally")]
    public void Material2CheckboxWidgetStateBorderSideAppliesUnconditionally()
    {
        using FrameworkDartTester tester = CreateTester();
        var borderColor = new Color(0xfff44336);
        var side = new BorderSide(width: 4, color: borderColor);
        var theme = new ThemeData(useMaterial3: false);

        Widget BuildApp(bool? value = null, bool enabled = true) => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Checkbox(
                        value: value,
                        tristate: value == null,
                        onChanged: enabled ? newValue => { } : null,
                        side: WidgetStateBorderSide.ResolveWith(states => side)))));

        void ExpectBorder()
        {
            PaintAssert.Paints(
                tester.RenderObject<RenderBox>(Find.ByType<Checkbox>()),
                PaintPattern.Paints.DRRect(
                    color: borderColor,
                    outer: RRect.FromLTRBR(15, 15, 33, 33, Radius.Circular(1)),
                    inner: RRect.FromLTRBR(19, 19, 29, 29, Radius.Zero)));
        }

        tester.PumpWidget(BuildApp(value: false));
        tester.PumpAndSettle();
        ExpectBorder();

        tester.PumpWidget(BuildApp(value: false, enabled: false));
        tester.PumpAndSettle();
        ExpectBorder();

        tester.PumpWidget(BuildApp(value: true));
        tester.PumpAndSettle();
        ExpectBorder();

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        ExpectBorder();
    }

    [Fact(DisplayName = "Material3 - Checkbox WidgetStateBorderSide applies unconditionally")]
    public void Material3CheckboxWidgetStateBorderSideAppliesUnconditionally()
    {
        using FrameworkDartTester tester = CreateTester();
        var borderColor = new Color(0xfff44336);
        var side = new BorderSide(width: 4, color: borderColor);
        var theme = new ThemeData();

        Widget BuildApp(bool? value = null, bool enabled = true) => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Checkbox(
                        value: value,
                        tristate: value == null,
                        onChanged: enabled ? newValue => { } : null,
                        side: WidgetStateBorderSide.ResolveWith(states => side)))));

        void ExpectBorder()
        {
            PaintAssert.Paints(
                tester.RenderObject<RenderBox>(Find.ByType<Checkbox>()),
                PaintPattern.Paints.DRRect(
                    color: borderColor,
                    outer: RRect.FromLTRBR(15, 15, 33, 33, Radius.Circular(2)),
                    inner: RRect.FromLTRBR(19, 19, 29, 29, Radius.Zero)));
        }

        tester.PumpWidget(BuildApp(value: false));
        tester.PumpAndSettle();
        ExpectBorder();

        tester.PumpWidget(BuildApp(value: false, enabled: false));
        tester.PumpAndSettle();
        ExpectBorder();

        tester.PumpWidget(BuildApp(value: true));
        tester.PumpAndSettle();
        ExpectBorder();

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        ExpectBorder();
    }

    [Fact(DisplayName = "disabled checkbox shows tooltip")]
    public void DisabledCheckboxShowsTooltip()
    {
        using FrameworkDartTester tester = CreateTester();
        const string longPressTooltip = "long press tooltip";
        const string tapTooltip = "tap tooltip";
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(
                child: new Tooltip(message: longPressTooltip, child: new Checkbox(value: true, onChanged: null)))));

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
                    child: new Checkbox(value: true, onChanged: null)))));

        tester.Pump(TimeSpan.FromDays(1));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(tapTooltip));
        Finds.Nothing(Find.Text(longPressTooltip));

        Finder tooltip1 = Find.ByType<Tooltip>();
        tester.Tap(tooltip1);
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.Text(tapTooltip));
    }

    [Fact(DisplayName = "Material3 - Checkbox has default error color when isError is set to true")]
    public void Material3CheckboxHasDefaultErrorColorWhenIsErrorIsSetToTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Checkbox");
        AddTearDown(() => focusNode.Dispose());
        var themeData = new ThemeData();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool? value = true;
        Widget BuildApp(bool autoFocus = true) => new MaterialApp(
            theme: themeData,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Checkbox(
                            isError: true,
                            value: value,
                            onChanged: newValue => setState(() => value = newValue),
                            autofocus: autoFocus,
                            focusNode: focusNode)))));

        // Focused
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle(color: themeData.ColorScheme.Error.WithOpacity(0.1))
                .RRect(color: themeData.ColorScheme.Error)
                .Path(color: themeData.ColorScheme.OnError));

        // Default color
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildApp(autoFocus: false));
        tester.PumpAndSettle();
        Assert.False(focusNode.HasPrimaryFocus);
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

        // Start pressing
        TestGesture gestureLongPress = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.Pump();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints
                .Circle(color: themeData.ColorScheme.Error.WithOpacity(0.1))
                .RRect(color: themeData.ColorScheme.Error));
        gestureLongPress.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "Material3 - Checkbox WidgetStateBorderSide applies in error states")]
    public void Material3CheckboxWidgetStateBorderSideAppliesInErrorStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Checkbox");
        AddTearDown(() => focusNode.Dispose());
        var themeData = new ThemeData();
        var borderColor = new Color(0xffffeb3b);
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        bool? value = false;
        Widget BuildApp(bool autoFocus = true) => new MaterialApp(
            theme: themeData,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Checkbox(
                            isError: true,
                            side: WidgetStateBorderSide.ResolveWith(states =>
                            {
                                if (states.Contains(WidgetState.Error))
                                {
                                    return new BorderSide(color: borderColor, width: 4);
                                }

                                return new BorderSide(color: MaterialColors.Red, width: 2);
                            }),
                            value: value,
                            onChanged: newValue => setState(() => value = newValue),
                            autofocus: autoFocus,
                            focusNode: focusNode)))));

        void ExpectBorder()
        {
            PaintAssert.Paints(
                tester.RenderObject<RenderBox>(Find.ByType<Checkbox>()),
                PaintPattern.Paints.DRRect(
                    color: borderColor,
                    outer: RRect.FromLTRBR(15, 15, 33, 33, Radius.Circular(2)),
                    inner: RRect.FromLTRBR(19, 19, 29, 29, Radius.Zero)));
        }

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        ExpectBorder();

        // Focused
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        ExpectBorder();

        // Default color
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildApp(autoFocus: false));
        tester.PumpAndSettle();
        Assert.False(focusNode.HasPrimaryFocus);
        ExpectBorder();

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<Checkbox>()));
        tester.PumpAndSettle();
        ExpectBorder();

        // Start pressing
        TestGesture gestureLongPress = tester.StartGesture(
            tester.GetCenter(Find.ByType<Checkbox>()),
            PointerDeviceKind.Touch);
        tester.Pump();
        ExpectBorder();
        gestureLongPress.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "Material3 - Checkbox has correct default shape")]
    public void Material3CheckboxHasCorrectDefaultShape()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();

        Widget BuildApp() => new MaterialApp(
            theme: themeData,
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) => new Checkbox(value: false, onChanged: newValue => { })))));

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();

        OutlinedBorder? expectedShape = themeData.CheckboxTheme.Shape;
        Assert.Equal(expectedShape, tester.Widget<Checkbox>(Find.ByType<Checkbox>()).Shape);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>())),
            PaintPattern.Paints.DRRect(
                outer: RRect.FromLTRBR(15.0, 15.0, 33.0, 33.0, Radius.Circular(2)),
                inner: RRect.FromLTRBR(17.0, 17.0, 31.0, 31.0, Radius.Zero)));
    }

    [Fact(DisplayName = "Checkbox.adaptive shows the correct platform widget")]
    public void CheckboxAdaptiveShowsTheCorrectPlatformWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp(TargetPlatform platform) => new MaterialApp(
            theme: new ThemeData(platform: platform),
            home: new Material.Material(
                child: new Center(
                    child: new StatefulBuilder(
                        builder: (context, setState) =>
                            Checkbox.Adaptive(value: false, onChanged: newValue => { })))));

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

    [DebugOnlyTheory(DisplayName = "Checkbox.adaptive respects Checkbox.mouseCursor on iOS/macOS")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void CheckboxAdaptiveRespectsCheckboxMouseCursorOnIOSMacOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp(MouseCursor? mouseCursor = null) => new MaterialApp(
            home: new Material.Material(
                child: Checkbox.Adaptive(value: true, onChanged: newValue => { }, mouseCursor: mouseCursor)));

        tester.PumpWidget(BuildApp());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<CupertinoCheckbox>()));
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(Find.ByType<CupertinoCheckbox>()));
        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));

        // Test mouse cursor can be configured.
        tester.PumpWidget(BuildApp(mouseCursor: SystemMouseCursors.Click));
        Assert.Equal(SystemMouseCursors.Click, ActiveCursor(gesture));

        // Test Checkbox.adaptive can resolve a WidgetStateMouseCursor.
        tester.PumpWidget(BuildApp(mouseCursor: new SelectedGrabMouseCursor()));
        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor(gesture));

        gesture.RemovePointer();
    }

    [Fact(DisplayName = "Material2 - Checkbox respects fillColor when it is unchecked")]
    public void Material2CheckboxRespectsFillColorWhenItIsUnchecked()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        var activeBackgroundColor = new Color(0xff123456);
        var inactiveBackgroundColor = new Color(0xff654321);

        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Checkbox(
                        fillColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                        {
                            if (states.Contains(WidgetState.Selected))
                            {
                                return activeBackgroundColor;
                            }

                            return inactiveBackgroundColor;
                        }),
                        value: false,
                        onChanged: enabled ? newValue => { } : null))));

        RenderBox GetCheckboxRenderer() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        // Checkbox is unselected, so the default BorderSide appears and fillColor is checkbox's background color.
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.DRRect(color: theme.UnselectedWidgetColor));
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: inactiveBackgroundColor));

        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.DRRect(color: theme.DisabledColor));
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: inactiveBackgroundColor));
    }

    [Fact(DisplayName = "Material3 - Checkbox respects fillColor when it is unchecked")]
    public void Material3CheckboxRespectsFillColorWhenItIsUnchecked()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        var activeBackgroundColor = new Color(0xff123456);
        var inactiveBackgroundColor = new Color(0xff654321);

        Widget BuildApp(bool enabled = true) => new MaterialApp(
            theme: theme,
            home: new Material.Material(
                child: new Center(
                    child: new Checkbox(
                        fillColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                        {
                            if (states.Contains(WidgetState.Selected))
                            {
                                return activeBackgroundColor;
                            }

                            return inactiveBackgroundColor;
                        }),
                        value: false,
                        onChanged: enabled ? newValue => { } : null))));

        RenderBox GetCheckboxRenderer() => tester.RenderObject<RenderBox>(Find.ByType<Checkbox>());

        // Checkbox is unselected, so the default BorderSide appears and fillColor is checkbox's background color.
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetCheckboxRenderer(),
            PaintPattern.Paints.DRRect(color: theme.ColorScheme.OnSurfaceVariant));
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: inactiveBackgroundColor));

        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetCheckboxRenderer(),
            PaintPattern.Paints.DRRect(color: theme.ColorScheme.OnSurface.WithOpacity(0.38)));
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: inactiveBackgroundColor));
    }

    [Fact(DisplayName = "Checkbox renders at zero area")]
    public void CheckboxRendersAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: SizedBox.Shrink(child: new Scaffold(body: new Checkbox(value: true, onChanged: null))))));
        Assert.Null(tester.TakeException());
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
