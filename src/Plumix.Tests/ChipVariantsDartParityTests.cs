using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/action_chip.dart, choice_chip.dart, filter_chip.dart,
// input_chip.dart, chip_theme.dart
// Mirrors material-ui-src/test/{action,choice,filter,input}_chip_test.dart and chip_theme_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class ChipVariantsDartParityTests : IDisposable
{
    private const string Label = "filter chip";

    private readonly FrameworkDartTester _tester;

    public ChipVariantsDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester(fakeGestureTimers: true, semanticsEnabled: true);
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    public enum Kind
    {
        Action,
        ActionElevated,
        Choice,
        ChoiceElevated,
        Filter,
        FilterElevated,
        Input,
    }

    private void Pump(Widget child, ThemeData? theme = null)
    {
        _tester.PumpWidget(ChipDartParityTests.WrapForChip(new Center(child: child), theme: theme));
        _tester.PumpAndSettle();
    }

    private static ThemeData Ahem(bool useMaterial3 = true) =>
        new(fontFamily: TestFonts.Ahem, useMaterial3: useMaterial3);

    private static Widget Build(
        Kind kind,
        bool enabled = true,
        bool selected = false,
        MouseCursor? mouseCursor = null,
        FocusNode? focusNode = null,
        ChipAnimationStyle? chipAnimationStyle = null,
        IconThemeData? iconTheme = null,
        Clip clipBehavior = Clip.None,
        WidgetStateProperty<Color?>? color = null)
    {
        var label = new Text(Label);
        Action? onPressed = enabled ? () => { } : null;
        Action<bool>? onSelected = enabled ? _ => { } : null;
        var avatar = iconTheme is null ? null : new Icon(Icons.Favorite);
        return kind switch
        {
            Kind.Action => new ActionChip(
                label,
                onPressed: onPressed,
                avatar: avatar,
                mouseCursor: mouseCursor,
                focusNode: focusNode,
                chipAnimationStyle: chipAnimationStyle,
                iconTheme: iconTheme,
                clipBehavior: clipBehavior,
                color: color),
            Kind.ActionElevated => ActionChip.Elevated(
                label,
                onPressed: onPressed,
                avatar: avatar,
                mouseCursor: mouseCursor,
                focusNode: focusNode,
                chipAnimationStyle: chipAnimationStyle,
                iconTheme: iconTheme,
                clipBehavior: clipBehavior,
                color: color),
            Kind.Choice => new ChoiceChip(
                label,
                selected: selected,
                onSelected: onSelected,
                avatar: avatar,
                mouseCursor: mouseCursor,
                focusNode: focusNode,
                chipAnimationStyle: chipAnimationStyle,
                iconTheme: iconTheme,
                clipBehavior: clipBehavior,
                color: color),
            Kind.ChoiceElevated => ChoiceChip.Elevated(
                label,
                selected: selected,
                onSelected: onSelected,
                avatar: avatar,
                mouseCursor: mouseCursor,
                focusNode: focusNode,
                chipAnimationStyle: chipAnimationStyle,
                iconTheme: iconTheme,
                clipBehavior: clipBehavior,
                color: color),
            Kind.Filter => new FilterChip(
                label,
                onSelected: onSelected,
                selected: selected,
                avatar: avatar,
                mouseCursor: mouseCursor,
                focusNode: focusNode,
                chipAnimationStyle: chipAnimationStyle,
                iconTheme: iconTheme,
                clipBehavior: clipBehavior,
                color: color),
            Kind.FilterElevated => FilterChip.Elevated(
                label,
                onSelected: onSelected,
                selected: selected,
                avatar: avatar,
                mouseCursor: mouseCursor,
                focusNode: focusNode,
                chipAnimationStyle: chipAnimationStyle,
                iconTheme: iconTheme,
                clipBehavior: clipBehavior,
                color: color),
            _ => new InputChip(
                label,
                isEnabled: enabled,
                onSelected: onSelected,
                selected: selected,
                avatar: avatar,
                mouseCursor: mouseCursor,
                focusNode: focusNode,
                chipAnimationStyle: chipAnimationStyle,
                iconTheme: iconTheme,
                clipBehavior: clipBehavior,
                color: color),
        };
    }

    private MaterialWidget ChipMaterial() => _tester.Widget<MaterialWidget>(
        Find.Descendant(of: Find.ByType<RawChip>(), matching: Find.ByType<MaterialWidget>()));

    private RenderBox MaterialBox() => _tester.FirstRenderObject<RenderBox>(
        Find.Descendant(of: Find.ByType<RawChip>(), matching: Find.ByType<CustomPaint>()));

    private Color? InkColor() =>
        Assert.IsType<ShapeDecoration>(_tester.Widget<Ink>(Find.ByType<Ink>()).Decoration).Color;

    private Color? LabelColor() => _tester.Widget<DefaultTextStyle>(
        Find.Ancestor(of: Find.Text(Label), matching: Find.ByType<DefaultTextStyle>()).First).Style.Color;

    private Color? AncestorIconColor(IconData icon) => _tester.FirstWidget<IconTheme>(
        Find.Ancestor(of: Find.ByIcon(icon), matching: Find.ByType<IconTheme>())).Data.Color;

    private static void SameColor(Color? expected, Color? actual)
    {
        if (expected is null)
        {
            Assert.Null(actual);
            return;
        }

        ColorMatchers.AssertSameColorAs(expected, actual);
    }

    public static TheoryData<Kind, bool, bool> M3States()
    {
        var data = new TheoryData<Kind, bool, bool>();
        foreach (Kind kind in Enum.GetValues<Kind>())
        {
            foreach (bool enabled in new[] { true, false })
            {
                data.Add(kind, enabled, false);
                if (kind is not (Kind.Action or Kind.ActionElevated))
                {
                    data.Add(kind, enabled, true);
                }
            }
        }

        return data;
    }

    // Flutter: 'Material3 - ActionChip defaults', 'Material3 - ActionChip.elevated defaults' and the same
    // tests of ChoiceChip and FilterChip
    [Theory]
    [MemberData(nameof(M3States))]
    public void Material3Defaults(Kind kind, bool enabled, bool selected)
    {
        ThemeData theme = Ahem();
        ColorScheme colors = theme.ColorScheme;
        bool elevated = kind is Kind.ActionElevated or Kind.ChoiceElevated or Kind.FilterElevated;
        Pump(Build(kind, enabled, selected), theme);

        if (!selected)
        {
            Assert.InRange(_tester.GetSize(Find.ByType<RawChip>()).Width, 189.09, 189.11);
            Assert.Equal(48.0, _tester.GetSize(Find.ByType<RawChip>()).Height);
        }

        if (enabled)
        {
            SameColor(
                kind is Kind.Action or Kind.ActionElevated ? colors.OnSurface
                : selected ? colors.OnSecondaryContainer
                : colors.OnSurfaceVariant,
                LabelColor());
        }

        MaterialWidget material = ChipMaterial();
        Assert.Equal(elevated && enabled ? 1.0 : 0.0, material.Elevation);
        SameColor(
            selected ? null
            : elevated ? colors.Shadow
            : MaterialColors.Transparent,
            material.ShadowColor);
        SameColor(MaterialColors.Transparent, material.SurfaceTintColor);
        Color side = elevated || selected ? MaterialColors.Transparent
            : enabled ? colors.OutlineVariant
            : colors.OnSurface.WithOpacity(0.12);
        Assert.Equal(
            new RoundedRectangleBorder(
                side: new BorderSide(color: side),
                borderRadius: BorderRadius.All(Radius.Circular(8.0))),
            material.Shape);
        SameColor(
            selected ? enabled ? colors.SecondaryContainer : colors.OnSurface.WithOpacity(0.12)
            : !elevated ? null
            : enabled ? colors.SurfaceContainerLow
            : colors.OnSurface.WithOpacity(0.12),
            InkColor());
    }

    // Flutter: 'Material2 - ActionChip defaults' and the same tests of ChoiceChip and FilterChip
    [Theory]
    [InlineData(Kind.Action, true, false)]
    [InlineData(Kind.Choice, true, false)]
    [InlineData(Kind.Choice, false, false)]
    [InlineData(Kind.Choice, true, true)]
    [InlineData(Kind.Choice, false, true)]
    [InlineData(Kind.Filter, true, false)]
    [InlineData(Kind.Filter, false, false)]
    [InlineData(Kind.Filter, true, true)]
    [InlineData(Kind.Filter, false, true)]
    public void Material2Defaults(Kind kind, bool enabled, bool selected)
    {
        ThemeData theme = Ahem(useMaterial3: false);
        Pump(Build(kind, enabled, selected), theme);
        if (!selected)
        {
            Assert.Equal(new Size(178.0, 48.0), _tester.GetSize(Find.ByType<RawChip>()));
        }

        SameColor(theme.TextTheme.BodyLarge!.Color!.WithAlpha(0xde), LabelColor());
        Assert.Equal(0, ChipMaterial().Elevation);
        SameColor(MaterialColors.Black, ChipMaterial().ShadowColor);
        Assert.Equal(new StadiumBorder(), ChipMaterial().Shape);
        SameColor(
            selected ? MaterialColors.Black.WithAlpha(0x3d)
            : enabled ? MaterialColors.Black.WithAlpha(0x1f)
            : MaterialColors.Black38,
            InkColor());
    }

    // Flutter: 'ActionChip clipBehavior properly passes through to the Material',
    // 'ActionChip.chipAnimationStyle is passed to RawChip', 'ChoiceChip passes iconTheme property to
    // RawChip', 'ActionChip uses provided iconTheme' and the same tests of the other chips
    [Theory]
    [InlineData(Kind.Action)]
    [InlineData(Kind.ActionElevated)]
    [InlineData(Kind.Choice)]
    [InlineData(Kind.ChoiceElevated)]
    [InlineData(Kind.Filter)]
    [InlineData(Kind.FilterElevated)]
    [InlineData(Kind.Input)]
    public void PropertiesPassToTheRawChip(Kind kind)
    {
        ThemeData theme = Ahem();
        var style = new ChipAnimationStyle(
            EnableAnimation: new AnimationStyle(Duration: TimeSpan.FromMilliseconds(100)),
            SelectAnimation: AnimationStyle.NoAnimation);
        var iconTheme = new IconThemeData(Color: MaterialColors.Red);
        Pump(Build(
            kind,
            clipBehavior: Clip.AntiAlias,
            chipAnimationStyle: style,
            iconTheme: iconTheme), theme);
        RawChip rawChip = _tester.Widget<RawChip>(Find.ByType<RawChip>());
        Assert.Equal(style, rawChip.ChipAnimationStyle);
        Assert.Equal(iconTheme, rawChip.IconTheme);
        Assert.Equal(Clip.AntiAlias, ChipMaterial().ClipBehavior);
        SameColor(MaterialColors.Red, AncestorIconColor(Icons.Favorite));

        Pump(Build(kind, iconTheme: new IconThemeData()), theme);
        Assert.Equal(Clip.None, ChipMaterial().ClipBehavior);
    }

    // Flutter: 'ActionChip.color resolves material states' and the same tests of the other chips
    [Theory]
    [InlineData(Kind.Action)]
    [InlineData(Kind.ActionElevated)]
    [InlineData(Kind.Choice)]
    [InlineData(Kind.ChoiceElevated)]
    [InlineData(Kind.Filter)]
    [InlineData(Kind.FilterElevated)]
    [InlineData(Kind.Input)]
    public void ColorResolvesStates(Kind kind)
    {
        var disabledSelected = new Color(0xffffff00);
        var disabledColor = new Color(0xff00ff00);
        var backgroundColor = new Color(0xff0000ff);
        var selectedColor = new Color(0xffff0000);
        WidgetStateProperty<Color?> color = WidgetStateProperty<Color?>.ResolveWith(states =>
            states.Contains(WidgetState.Disabled)
                ? states.Contains(WidgetState.Selected) ? disabledSelected : disabledColor
                : states.Contains(WidgetState.Selected) ? selectedColor : backgroundColor);

        void Check(bool enabled, bool selected, Color expected)
        {
            Pump(Build(kind, enabled, selected, color: color));
            PaintAssert.Paints(MaterialBox(), PaintPattern.Paints.RRect(color: expected));
        }

        Check(enabled: true, selected: false, backgroundColor);
        Check(enabled: false, selected: false, disabledColor);
        if (kind is not (Kind.Action or Kind.ActionElevated))
        {
            Check(enabled: true, selected: true, selectedColor);
            Check(enabled: false, selected: true, disabledSelected);
        }
    }

    // Flutter: 'ActionChip has expected default mouse cursor on hover', 'ActionChip mouse cursor behavior',
    // 'Mouse cursor resolves in focused/unfocused/disabled states' and the same tests of the other chips
    [DebugOnlyTheory]
    [InlineData(Kind.Action)]
    [InlineData(Kind.Choice)]
    [InlineData(Kind.Filter)]
    [InlineData(Kind.Input)]
    public void MouseCursorBehavior(Kind kind)
    {
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var focusNode = new FocusNode(debugLabel: "Chip");
        Pump(Build(kind, focusNode: focusNode));
        TestGesture gesture = _tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(_tester.GetCenter(Find.Text(Label)));
        _tester.Pump();

        MouseCursor? Active()
        {
            _tester.Pump();
            return RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);
        }

        Assert.Equal(SystemMouseCursors.Basic, Active());
        Pump(Build(kind, focusNode: focusNode, mouseCursor: SystemMouseCursors.Grab));
        Assert.Equal(SystemMouseCursors.Grab, Active());

        MouseCursor cursor = WidgetStateMouseCursor.ResolveWith(states =>
            states.Contains(WidgetState.Disabled) ? SystemMouseCursors.Forbidden
            : states.Contains(WidgetState.Focused) ? SystemMouseCursors.Grab
            : SystemMouseCursors.Basic);
        Pump(Build(kind, focusNode: focusNode, mouseCursor: cursor));
        Assert.Equal(SystemMouseCursors.Basic, Active());
        focusNode.RequestFocus();
        _tester.Pump();
        Assert.Equal(SystemMouseCursors.Grab, Active());
        Pump(Build(kind, enabled: false, focusNode: focusNode, mouseCursor: cursor));
        Assert.Equal(SystemMouseCursors.Forbidden, Active());
        gesture.RemovePointer();
    }

    // Flutter: 'Material2/3 - Filter chip check mark color is determined by platform brightness when
    // light/dark', 'Material2/3 - Input chip disabled check mark color ...'
    [Theory]
    [InlineData(Kind.Filter, false, Brightness.Light)]
    [InlineData(Kind.Filter, false, Brightness.Dark)]
    [InlineData(Kind.Filter, true, Brightness.Light)]
    [InlineData(Kind.Filter, true, Brightness.Dark)]
    [InlineData(Kind.Input, false, Brightness.Light)]
    [InlineData(Kind.Input, false, Brightness.Dark)]
    [InlineData(Kind.Input, true, Brightness.Light)]
    [InlineData(Kind.Input, true, Brightness.Dark)]
    public void CheckmarkColorFollowsTheBrightness(Kind kind, bool useMaterial3, Brightness brightness)
    {
        var theme = new ThemeData(brightness: brightness, useMaterial3: useMaterial3);
        bool enabled = kind == Kind.Filter;
        Widget chip = enabled
            ? new FilterChip(new SizedBox(width: 100, height: 100), selected: true, onSelected: _ => { })
            : new InputChip(
                new SizedBox(width: 100, height: 100),
                selected: true,
                isEnabled: false,
                showCheckmark: true);
        Pump(chip, theme);
        Color expected = useMaterial3
            ? enabled ? theme.ColorScheme.OnSecondaryContainer : theme.ColorScheme.OnSurface
            : (brightness == Brightness.Light ? MaterialColors.Black : MaterialColors.White).WithAlpha(0xde);
        ExpectCheckmarkColor(expected);
    }

    private void ExpectCheckmarkColor(Color color) => PaintAssert.Paints(
        MaterialBox(),
        PaintPattern.Paints.Path(color: color, style: PaintingStyle.Stroke));

    // Flutter: 'Filter chip check mark color can be set by the chip theme', '... by the chip constructor',
    // '... even when a theme color is specified' and the same tests of InputChip
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CheckmarkColorCanBeSet(bool filter)
    {
        var themeColor = new Color(0xff00ff00);
        var widgetColor = new Color(0xffff0000);

        void Check(Color? theme, Color? widget, Color expected)
        {
            var label = new SizedBox(width: 100, height: 100);
            Widget chip = filter
                ? new FilterChip(label, selected: true, onSelected: _ => { }, checkmarkColor: widget)
                : new InputChip(label, selected: true, isEnabled: false, checkmarkColor: widget);
            Pump(theme is null ? chip : new ChipTheme(new ChipThemeData(CheckmarkColor: theme), chip));
            ExpectCheckmarkColor(expected);
        }

        Check(themeColor, null, themeColor);
        Check(null, widgetColor, widgetColor);
        Check(themeColor, widgetColor, widgetColor);
    }

    // Flutter: 'RawChip respects checkmark properties from ChipTheme', 'ChoiceChip passes showCheckmark
    // from ChipTheme to RawChip', 'ChoiceChip passes checkmark properties to RawChip'
    [Fact]
    public void CheckmarkPropertiesComeFromTheTheme()
    {
        var red = new Color(0xffff0000);
        Widget Raw() => new RawChip(
            selected: true,
            label: new SizedBox(width: 100, height: 100),
            onSelected: _ => { });
        PaintPattern Checkmark() => PaintPattern.Paints.Path(color: red, style: PaintingStyle.Stroke);

        Pump(new ChipTheme(new ChipThemeData(CheckmarkColor: red), Raw()));
        PaintAssert.Paints(MaterialBox(), Checkmark());
        Pump(new ChipTheme(new ChipThemeData(ShowCheckmark: false, CheckmarkColor: red), Raw()));
        PaintAssert.DoesNotPaint(MaterialBox(), Checkmark());

        Pump(new ChipTheme(
            new ChipThemeData(ShowCheckmark: false),
            new ChoiceChip(new Text("Test"), selected: true)));
        Assert.False(_tester.Widget<RawChip>(Find.ByType<RawChip>()).ShowCheckmark);
        Pump(new ChoiceChip(new Text("Test"), selected: true, showCheckmark: false, checkmarkColor: red));
        Assert.False(_tester.Widget<RawChip>(Find.ByType<RawChip>()).ShowCheckmark);
        Assert.Equal(red, _tester.Widget<RawChip>(Find.ByType<RawChip>()).CheckmarkColor);
    }

    // Flutter: 'Material3 - width should not change with selection'
    [Fact]
    public void WidthDoesNotChangeWithSelection()
    {
        foreach (bool selected in new[] { false, true })
        {
            Pump(
                new FilterChip(
                    new Text("FilterChip"),
                    showCheckmark: false,
                    selected: selected,
                    onSelected: _ => { }),
                Ahem());
            Assert.Equal(175.0, _tester.GetSize(Find.ByType<FilterChip>()).Width, 6);
        }
    }

    // Flutter: 'Material3 - FilterChip supports delete button', 'Material2 - FilterChip supports delete button'
    [Theory]
    [InlineData(false, true, 195.0)]
    [InlineData(true, true, 321.9)]
    [InlineData(false, false, 188.0)]
    [InlineData(true, false, 314.0)]
    public void FilterChipSupportsADeleteButton(bool elevated, bool useMaterial3, double width)
    {
        ThemeData theme = Ahem(useMaterial3);
        IconData icon = useMaterial3 ? Icons.Clear : Icons.Cancel;
        Pump(
            elevated
                ? FilterChip.Elevated(new Text("Elevated FilterChip"), onDeleted: () => { }, onSelected: _ => { })
                : new FilterChip(new Text("FilterChip"), onDeleted: () => { }, onSelected: _ => { }),
            theme);
        Size size = _tester.GetSize(Find.ByType<FilterChip>());
        Assert.Equal(width, size.Width, 3);
        Assert.Equal(48.0, size.Height);
        Assert.Equal(new Size(18.0, 18.0), _tester.GetSize(Find.ByIcon(icon)));
        SameColor(
            useMaterial3 ? theme.ColorScheme.OnSurfaceVariant : theme.IconTheme.Color!.WithAlpha(0xde),
            AncestorIconColor(icon));
    }

    // Flutter: 'FilterChip delete button control test', 'Delete button is visible on disabled FilterChip'
    [Fact]
    public void FilterChipDeleteButton()
    {
        int deleted = 0;
        Pump(new FilterChip(new Text("FilterChip"), onDeleted: () => deleted++, onSelected: _ => { }));
        _tester.Tap(Find.ByIcon(Icons.Clear));
        _tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(1, deleted);
        _tester.Tap(Find.ByIcon(Icons.Clear));
        _tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(2, deleted);

        Pump(new FilterChip(new Text("Label"), onSelected: null, onDeleted: () => { }));
        Finds.OneWidget(Find.ByIcon(Icons.Clear));
        _tester.Tap(Find.ByIcon(Icons.Clear));
        Assert.Equal(2, deleted);
    }

    // Flutter: 'Material3 - Default FilterChip icon colors'
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void DefaultFilterChipIconColors(bool elevated, bool selected)
    {
        ThemeData theme = Ahem();
        Pump(
            elevated
                ? FilterChip.Elevated(
                    new Text("Elevated"),
                    avatar: new Icon(Icons.Favorite),
                    deleteIcon: new Icon(Icons.Delete),
                    onSelected: _ => { },
                    selected: selected,
                    onDeleted: () => { })
                : new FilterChip(
                    new Text("Flat"),
                    avatar: new Icon(Icons.Favorite),
                    deleteIcon: new Icon(Icons.Delete),
                    onSelected: _ => { },
                    selected: selected,
                    onDeleted: () => { }),
            theme);
        SameColor(
            selected ? theme.ColorScheme.OnSecondaryContainer : theme.ColorScheme.Primary,
            AncestorIconColor(Icons.Favorite));
        SameColor(
            selected ? theme.ColorScheme.OnSecondaryContainer : theme.ColorScheme.OnSurfaceVariant,
            AncestorIconColor(Icons.Delete));
    }

    // Flutter: 'loses focus when disabled', 'cannot be traversed to when disabled'
    [Fact]
    public void InputChipFocus()
    {
        var focusNode = new FocusNode(debugLabel: "InputChip");
        InputChip Chip(bool enabled) => new(
            new Text("Chip A"),
            focusNode: focusNode,
            autofocus: true,
            shape: new RoundedRectangleBorder(),
            avatar: new CircleAvatar(child: new Text("A")),
            onPressed: enabled ? () => { } : null);
        Pump(Chip(enabled: true));
        Assert.True(focusNode.HasPrimaryFocus);
        Pump(Chip(enabled: false));
        Assert.False(focusNode.HasPrimaryFocus);

        var focusNode1 = new FocusNode(debugLabel: "InputChip 1");
        var focusNode2 = new FocusNode(debugLabel: "InputChip 2");
        Pump(new FocusScope(child: new Column(children:
        [
            new InputChip(new Text("Chip A"), focusNode: focusNode1, autofocus: true, onPressed: () => { }),
            new InputChip(new Text("Chip B"), focusNode: focusNode2, autofocus: true),
        ])));
        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);
        Assert.False(focusNode1.NextFocus());
        _tester.Pump();
        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);
    }

    // Flutter: "Material3 - RawChip.shape's side is used when provided"
    [Fact]
    public void ThemeShapeSideIsUsedWhenProvided()
    {
        BorderRadius radius = BorderRadius.All(Radius.Circular(7.0));
        var shapeSide = new BorderSide(color: new Color(0xffff00ff));
        var side = new BorderSide(color: new Color(0xfffff000));
        var shape = new RoundedRectangleBorder(side: shapeSide, borderRadius: radius);
        Pump(new RawChip(label: new Text("RawChip")), new ThemeData(chipTheme: new ChipThemeData(Shape: shape)));
        Assert.Equal(shape, ChipMaterial().Shape);
        Pump(
            new RawChip(label: new Text("RawChip")),
            new ThemeData(chipTheme: new ChipThemeData(Shape: shape, Side: side)));
        Assert.Equal(new RoundedRectangleBorder(side: side, borderRadius: radius), ChipMaterial().Shape);
    }

    // Flutter: 'WidgetStateBorderSide properly lerp in ChipThemeData.side'
    [Fact]
    public void StatefulThemeSideLerps()
    {
        ColorScheme Scheme(Color seed) => ColorScheme.FromSeed(seedColor: seed);

        // paints..drrect(color: ...)
        static PaintPattern BorderColor(Color color) => PaintPattern.Paints.Something(call =>
            call.Method == "drawDRRect" && call.Color == color);

        void Build(ColorScheme scheme) => _tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                colorScheme: scheme,
                chipTheme: new ChipThemeData(Side: WidgetStateBorderSide.ResolveWith(_ =>
                    new BorderSide(color: scheme.Primary, width: 4.0)))),
            home: new Scaffold(body: new RawChip(label: new Text("Chip")))));

        ColorScheme red = Scheme(MaterialColors.Red);
        Build(red);
        _tester.PumpAndSettle();
        PaintAssert.Paints(MaterialBox(), BorderColor(red.Primary));

        ColorScheme blue = Scheme(MaterialColors.Blue);
        Build(blue);
        _tester.PumpAndSettle();
        PaintAssert.Paints(MaterialBox(), BorderColor(blue.Primary));
    }

    // Flutter: 'ChipThemeData lerps correctly'
    [Fact]
    public void ChipThemeDataLerps()
    {
        ChipThemeData Theme(Color color, Brightness brightness) => ChipThemeData.FromDefaults(
            secondaryColor: color,
            brightness: brightness,
            labelStyle: new ThemeData().TextTheme.BodyLarge!.CopyWith(color: color));
        ChipThemeData black = Theme(MaterialColors.Black, Brightness.Dark).CopyWith(
            elevation: 1.0,
            labelPadding: EdgeInsets.Symmetric(horizontal: 8.0),
            shape: new StadiumBorder(),
            side: new BorderSide(color: MaterialColors.Black),
            pressElevation: 4.0,
            showCheckmark: false,
            checkmarkColor: MaterialColors.Black);
        ChipThemeData white = Theme(MaterialColors.White, Brightness.Light).CopyWith(
            padding: EdgeInsets.All(2.0),
            labelPadding: EdgeInsets.Only(top: 8.0, bottom: 8.0),
            shape: new BeveledRectangleBorder(),
            side: new BorderSide(color: MaterialColors.White),
            elevation: 5.0,
            pressElevation: 10.0,
            showCheckmark: true,
            checkmarkColor: MaterialColors.White);
        var none = new HashSet<WidgetState>();
        var grey = new Color(0xff7f7f7f);

        ChipThemeData middle = ChipThemeData.Lerp(black, white, 0.5)!;
        SameColor(grey.WithAlpha(0x1f), middle.BackgroundColor);
        SameColor(grey.WithAlpha(0xde), middle.DeleteIconColor);
        SameColor(grey.WithAlpha(0x0c), middle.DisabledColor);
        SameColor(grey.WithAlpha(0x3d), middle.SelectedColor);
        SameColor(grey, middle.Side!.Resolve(none)!.Value.Color);
        Assert.IsType<BeveledRectangleBorder>(middle.Shape);
        Assert.Equal(EdgeInsets.All(4.0), middle.LabelPadding);
        Assert.Equal(EdgeInsets.All(3.0), middle.Padding);
        Assert.True(middle.ShowCheckmark);
        Assert.Equal(Brightness.Light, middle.Brightness);

        ChipThemeData fromNull = ChipThemeData.Lerp(null, white, 0.25)!;
        SameColor(MaterialColors.White.WithAlpha(0x3f), fromNull.Side!.Resolve(none)!.Value.Color);
        Assert.IsType<BeveledRectangleBorder>(fromNull.Shape);
        Assert.Equal(1.25, fromNull.Elevation);

        ChipThemeData toNull = ChipThemeData.Lerp(black, null, 0.25)!;
        SameColor(MaterialColors.Black.WithAlpha(0xbf), toNull.Side!.Resolve(none)!.Value.Color);
        Assert.IsType<StadiumBorder>(toNull.Shape);
        Assert.False(toNull.ShowCheckmark);
        Assert.Equal(0.75, toNull.Elevation);
        Assert.Null(ChipThemeData.Lerp(null, null, 0.25));
    }
}
