using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/input_chip_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class InputChipUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "InputChip.color resolves material states")]
    public void InputChipColorResolvesMaterialStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var disabledSelectedColor = new Color(0xffffff00);
        var disabledColor = new Color(0xff00ff00);
        var backgroundColor = new Color(0xff0000ff);
        var selectedColor = new Color(0xffff0000);
        Widget BuildApp(bool enabled, bool selected)
        {
            return WrapForChip(child: new InputChip(
                onSelected: enabled ? _ => { } : null,
                selected: selected,
                color: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled) && states.Contains(WidgetState.Selected))
                    {
                        return disabledSelectedColor;
                    }
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return disabledColor;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return selectedColor;
                    }
                    return backgroundColor;
                }),
                label: new Text("InputChip")));
        }

        // Test enabled chip.
        tester.PumpWidget(BuildApp(enabled: true, selected: false));

        // Enabled chip should have the provided backgroundColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: backgroundColor));

        // Test disabled chip.
        tester.PumpWidget(BuildApp(enabled: false, selected: false));
        tester.PumpAndSettle();

        // Disabled chip should have the provided disabledColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: disabledColor));

        // Test enabled & selected chip.
        tester.PumpWidget(BuildApp(enabled: true, selected: true));
        tester.PumpAndSettle();

        // Enabled & selected chip should have the provided selectedColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: selectedColor));

        // Test disabled & selected chip.
        tester.PumpWidget(BuildApp(enabled: false, selected: true));
        tester.PumpAndSettle();

        // Disabled & selected chip should have the provided disabledSelectedColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: disabledSelectedColor));
    }

    [Fact(DisplayName = "InputChip uses provided state color properties")]
    public void InputChipUsesProvidedStateColorProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var disabledColor = new Color(0xff00ff00);
        var backgroundColor = new Color(0xff0000ff);
        var selectedColor = new Color(0xffff0000);
        Widget BuildApp(bool enabled, bool selected)
        {
            return WrapForChip(child: new InputChip(
                onSelected: enabled ? _ => { } : null,
                selected: selected,
                disabledColor: disabledColor,
                backgroundColor: backgroundColor,
                selectedColor: selectedColor,
                label: new Text("InputChip")));
        }

        // Test enabled chip.
        tester.PumpWidget(BuildApp(enabled: true, selected: false));

        // Enabled chip should have the provided backgroundColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: backgroundColor));

        // Test disabled chip.
        tester.PumpWidget(BuildApp(enabled: false, selected: false));
        tester.PumpAndSettle();

        // Disabled chip should have the provided disabledColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: disabledColor));

        // Test enabled & selected chip.
        tester.PumpWidget(BuildApp(enabled: true, selected: true));
        tester.PumpAndSettle();

        // Enabled & selected chip should have the provided selectedColor.
        PaintAssert.Paints(GetMaterialBox(tester), PaintPattern.Paints.RRect(color: selectedColor));
    }

    [Fact(DisplayName = "InputChip can be tapped")]
    public void InputChipCanBeTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: new InputChip(label: new Text("input chip")))));

        tester.Tap(Find.ByType<InputChip>());
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "loses focus when disabled")]
    public void LosesFocusWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "InputChip");
        tester.PumpWidget(WrapForChip(child: new InputChip(
            focusNode: focusNode,
            autofocus: true,
            shape: new RoundedRectangleBorder(),
            avatar: new CircleAvatar(child: new Text("A")),
            label: new Text("Chip A"),
            onPressed: () => { })));
        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        tester.PumpWidget(WrapForChip(child: new InputChip(
            focusNode: focusNode,
            autofocus: true,
            shape: new RoundedRectangleBorder(),
            avatar: new CircleAvatar(child: new Text("A")),
            label: new Text("Chip A"))));
        tester.Pump();
        Assert.False(focusNode.HasPrimaryFocus);

        focusNode.Dispose();
    }

    [Fact(DisplayName = "cannot be traversed to when disabled")]
    public void CannotBeTraversedToWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode1 = new FocusNode(debugLabel: "InputChip 1");
        var focusNode2 = new FocusNode(debugLabel: "InputChip 2");
        tester.PumpWidget(WrapForChip(child: new FocusScope(child: new Column(children: [
            new InputChip(focusNode: focusNode1, autofocus: true, label: new Text("Chip A"), onPressed: () => { }),
            new InputChip(focusNode: focusNode2, autofocus: true, label: new Text("Chip B"))
        ]))));
        tester.Pump();
        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);

        Assert.False(focusNode1.NextFocus());

        tester.Pump();
        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);

        focusNode1.Dispose();
        focusNode2.Dispose();
    }

    [Fact(DisplayName =
        "Material2 - Input chip disabled check mark color is determined by platform brightness when light")]
    public void Material2InputChipDisabledCheckMarkColorIsDeterminedByPlatformBrightnessWhenLight()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpCheckmarkChip(tester, chip: SelectedInputChip(), theme: new ThemeData(useMaterial3: false));

        ExpectCheckmarkColor(Find.ByType<InputChip>(), MaterialColors.Black.WithAlpha(0xde));
    }

    [Fact(DisplayName =
        "Material3 - Input chip disabled check mark color is determined by platform brightness when light")]
    public void Material3InputChipDisabledCheckMarkColorIsDeterminedByPlatformBrightnessWhenLight()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        PumpCheckmarkChip(tester, chip: SelectedInputChip(), theme: theme);

        ExpectCheckmarkColor(Find.ByType<InputChip>(), theme.ColorScheme.OnSurface);
    }

    [Fact(DisplayName =
        "Material2 - Input chip disabled check mark color is determined by platform brightness when dark")]
    public void Material2InputChipDisabledCheckMarkColorIsDeterminedByPlatformBrightnessWhenDark()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpCheckmarkChip(
            tester,
            chip: SelectedInputChip(),
            theme: new ThemeData(brightness: Brightness.Dark, useMaterial3: false));

        ExpectCheckmarkColor(Find.ByType<InputChip>(), MaterialColors.White.WithAlpha(0xde));
    }

    [Fact(DisplayName =
        "Material3 - Input chip disabled check mark color is determined by platform brightness when dark")]
    public void Material3InputChipDisabledCheckMarkColorIsDeterminedByPlatformBrightnessWhenDark()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = ThemeData.Dark;
        PumpCheckmarkChip(tester, chip: SelectedInputChip(), theme: theme);

        ExpectCheckmarkColor(Find.ByType<InputChip>(), theme.ColorScheme.OnSurface);
    }

    [Fact(DisplayName = "Input chip check mark color can be set by the chip theme")]
    public void InputChipCheckMarkColorCanBeSetByTheChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpCheckmarkChip(tester, chip: SelectedInputChip(), themeColor: new Color(0xff00ff00));

        ExpectCheckmarkColor(Find.ByType<InputChip>(), new Color(0xff00ff00));
    }

    [Fact(DisplayName = "Input chip check mark color can be set by the chip constructor")]
    public void InputChipCheckMarkColorCanBeSetByTheChipConstructor()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpCheckmarkChip(tester, chip: SelectedInputChip(checkmarkColor: new Color(0xff00ff00)));

        ExpectCheckmarkColor(Find.ByType<InputChip>(), new Color(0xff00ff00));
    }

    [Fact(DisplayName = "Input chip check mark color is set by chip constructor even when a theme color is specified")]
    public void InputChipCheckMarkColorIsSetByChipConstructorEvenWhenAThemeColorIsSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpCheckmarkChip(
            tester,
            chip: SelectedInputChip(checkmarkColor: new Color(0xffff0000)),
            themeColor: new Color(0xff00ff00));

        ExpectCheckmarkColor(Find.ByType<InputChip>(), new Color(0xffff0000));
    }

    [Fact(DisplayName = "InputChip clipBehavior properly passes through to the Material")]
    public void InputChipClipBehaviorProperlyPassesThroughToTheMaterial()
    {
        using FrameworkDartTester tester = CreateTester();
        var label = new Text("label");
        tester.PumpWidget(WrapForChip(child: new InputChip(label: label)));
        CheckChipMaterialClipBehavior(tester, Clip.None);

        tester.PumpWidget(WrapForChip(child: new InputChip(label: label, clipBehavior: Clip.AntiAlias)));
        CheckChipMaterialClipBehavior(tester, Clip.AntiAlias);
    }

    [Fact(DisplayName = "Material3 - Input chip has correct selected color when enabled")]
    public void Material3InputChipHasCorrectSelectedColorWhenEnabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        PumpCheckmarkChip(tester, chip: SelectedInputChip(enabled: true), theme: theme);

        RenderBox materialBox = GetMaterialBox(tester);
        PaintAssert.Paints(materialBox, PaintPattern.Paints.RRect(color: theme.ColorScheme.SecondaryContainer));
    }

    [Fact(DisplayName = "Material3 - Input chip has correct selected color when disabled")]
    public void Material3InputChipHasCorrectSelectedColorWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        PumpCheckmarkChip(tester, chip: SelectedInputChip(), theme: theme);

        RenderBox materialBox = GetMaterialBox(tester);
        PaintAssert.Paints(materialBox, PaintPattern.Paints.Path(color: theme.ColorScheme.OnSurface));
    }

    [Fact(DisplayName = "InputChip uses provided iconTheme")]
    public void InputChipUsesProvidedIconTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();

        Widget BuildChip(IconThemeData? iconTheme = null)
        {
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(child: new InputChip(
                    iconTheme: iconTheme,
                    avatar: new Icon(Icons.Add),
                    label: new Text("Test"))));
        }

        // Test default icon theme.
        tester.PumpWidget(BuildChip());

        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, GetIconData(tester).Color);

        // Test provided icon theme.
        tester.PumpWidget(BuildChip(iconTheme: new IconThemeData(Color: new Color(0xff00ff00))));

        Assert.Equal(new Color(0xff00ff00), GetIconData(tester).Color);
    }

    [Fact(DisplayName = "Delete button tooltip is not shown on disabled InputChip")]
    public void DeleteButtonTooltipIsNotShownOnDisabledInputChip()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildChip(bool enabled = true)
        {
            return WrapForChip(child: new InputChip(
                isEnabled: enabled,
                label: new Text("Label"),
                onDeleted: () => { }));
        }

        // Test enabled chip.
        tester.PumpWidget(BuildChip());

        Offset deleteButtonLocation = tester.GetCenter(Find.ByType<Icon>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(deleteButtonLocation);
        tester.Pump();

        // Delete button tooltip should be visible.
        Finds.OneWidget(FindTooltipContainer("Delete"));

        // Test disabled chip.
        tester.PumpWidget(BuildChip(enabled: false));
        tester.Pump();

        // Delete button tooltip should not be visible.
        Finds.Nothing(FindTooltipContainer("Delete"));
    }

    [Fact(DisplayName = "InputChip avatar layout constraints can be customized")]
    public void InputChipAvatarLayoutConstraintsCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        double border = 1.0;
        double iconSize = 18.0;
        double labelPadding = 8.0;
        double padding = 8.0;
        var labelSize = new Size(100, 100);

        Widget BuildChip(BoxConstraints? avatarBoxConstraints = null)
        {
            return WrapForChip(child: new Center(child: new InputChip(
                avatarBoxConstraints: avatarBoxConstraints,
                avatar: new Icon(Icons.Favorite),
                label: new Container(
                    width: labelSize.Width,
                    height: labelSize.Width,
                    color: new Color(0xFFFF0000)))));
        }

        // Test default avatar layout constraints.
        tester.PumpWidget(BuildChip());

        Assert.Equal(234.0, tester.GetSize(Find.ByType<InputChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<InputChip>()).Height);

        // Calculate the distance between avatar and chip edges.
        Offset chipTopLeft = tester.GetTopLeft(Find.ByWidget(GetMaterial(tester)));
        Offset avatarCenter = tester.GetCenter(Find.ByIcon(Icons.Favorite));
        Assert.Equal(avatarCenter.Dx - (labelSize.Width / 2) - padding - border, chipTopLeft.Dx);
        Assert.Equal(avatarCenter.Dy - (labelSize.Width / 2) - padding - border, chipTopLeft.Dy);

        // Calculate the distance between avatar and label.
        Offset labelTopLeft = tester.GetTopLeft(Find.ByType<Container>());
        Assert.Equal(avatarCenter.Dx + (labelSize.Width / 2) + labelPadding, labelTopLeft.Dx);

        // Test custom avatar layout constraints.
        tester.PumpWidget(BuildChip(avatarBoxConstraints: BoxConstraints.TightForFinite()));
        tester.Pump();

        Assert.Equal(152.0, tester.GetSize(Find.ByType<InputChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<InputChip>()).Height);

        // Calculate the distance between avatar and chip edges.
        chipTopLeft = tester.GetTopLeft(Find.ByWidget(GetMaterial(tester)));
        Assert.Equal(avatarCenter.Dx - (iconSize / 2) - padding - border, chipTopLeft.Dx);
        Assert.Equal(avatarCenter.Dy - (labelSize.Width / 2) - padding - border, chipTopLeft.Dy);

        // Calculate the distance between avatar and label.
        labelTopLeft = tester.GetTopLeft(Find.ByType<Container>());
        Assert.Equal(avatarCenter.Dx + (iconSize / 2) + labelPadding, labelTopLeft.Dx);
    }

    [Fact(DisplayName = "InputChip delete icon layout constraints can be customized")]
    public void InputChipDeleteIconLayoutConstraintsCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        double border = 1.0;
        double iconSize = 18.0;
        double labelPadding = 8.0;
        double padding = 8.0;
        var labelSize = new Size(100, 100);

        Widget BuildChip(BoxConstraints? deleteIconBoxConstraints = null)
        {
            return WrapForChip(child: new Center(child: new InputChip(
                deleteIconBoxConstraints: deleteIconBoxConstraints,
                onDeleted: () => { },
                label: new Container(
                    width: labelSize.Width,
                    height: labelSize.Width,
                    color: new Color(0xFFFF0000)))));
        }

        // Test default delete icon layout constraints.
        tester.PumpWidget(BuildChip());

        Assert.Equal(234.0, tester.GetSize(Find.ByType<InputChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<InputChip>()).Height);

        // Calculate the distance between delete icon and chip edges.
        Offset chipTopRight = tester.GetTopRight(Find.ByWidget(GetMaterial(tester)));
        Offset deleteIconCenter = tester.GetCenter(Find.ByIcon(Icons.Clear));
        Assert.Equal(deleteIconCenter.Dx + (labelSize.Width / 2) + padding + border, chipTopRight.Dx);
        Assert.Equal(deleteIconCenter.Dy - (labelSize.Width / 2) - padding - border, chipTopRight.Dy);

        // Calculate the distance between delete icon and label.
        Offset labelTopRight = tester.GetTopRight(Find.ByType<Container>());
        Assert.Equal(deleteIconCenter.Dx - (labelSize.Width / 2) - labelPadding, labelTopRight.Dx);

        // Test custom avatar layout constraints.
        tester.PumpWidget(BuildChip(deleteIconBoxConstraints: BoxConstraints.TightForFinite()));
        tester.Pump();

        Assert.Equal(152.0, tester.GetSize(Find.ByType<InputChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<InputChip>()).Height);

        // Calculate the distance between delete icon and chip edges.
        chipTopRight = tester.GetTopRight(Find.ByWidget(GetMaterial(tester)));
        Assert.Equal(deleteIconCenter.Dx + (iconSize / 2) + padding + border, chipTopRight.Dx);
        Assert.Equal(deleteIconCenter.Dy - (labelSize.Width / 2) - padding - border, chipTopRight.Dy);

        // Calculate the distance between delete icon and label.
        labelTopRight = tester.GetTopRight(Find.ByType<Container>());
        Assert.Equal(deleteIconCenter.Dx - (iconSize / 2) - labelPadding, labelTopRight.Dx);
    }

    [Fact(DisplayName = "InputChip.chipAnimationStyle is passed to RawChip")]
    public void InputChipChipAnimationStyleIsPassedToRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipAnimationStyle = new ChipAnimationStyle(
            EnableAnimation: new AnimationStyle(Duration: Durations.Short2),
            SelectAnimation: AnimationStyle.NoAnimation);

        tester.PumpWidget(WrapForChip(child: new Center(child: new InputChip(
            chipAnimationStyle: chipAnimationStyle,
            label: new Text("InputChip")))));

        Assert.Equal(chipAnimationStyle, tester.Widget<RawChip>(Find.ByType<RawChip>()).ChipAnimationStyle);
    }

    [DebugOnlyFact(DisplayName = "InputChip has expected default mouse cursor on hover")]
    public void InputChipHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(WrapForChip(child: new Center(child: new InputChip(
            label: new Text("Chip"),
            onPressed: () => { }))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(10, 10));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Offset chip = tester.GetCenter(Find.Text("Chip"));
        gesture.MoveTo(chip);
        tester.Pump();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "InputChip mouse cursor behavior")]
    public void InputChipMouseCursorBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        SystemMouseCursor customCursor = SystemMouseCursors.Grab;

        tester.PumpWidget(WrapForChip(child: new Center(child: new InputChip(
            mouseCursor: customCursor,
            label: new Text("Chip")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(10, 10));
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Offset chip = tester.GetCenter(Find.Text("Chip"));
        gesture.MoveTo(chip);
        tester.Pump();
        Assert.Equal(customCursor, ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "Mouse cursor resolves in focused/unfocused/disabled states")]
    public void MouseCursorResolvesInFocusedUnfocusedDisabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var focusNode = new FocusNode(debugLabel: "Chip");
        AddTearDown(() => focusNode.Dispose());

        Widget BuildChip(bool enabled)
        {
            return WrapForChip(child: new Center(child: new InputChip(
                mouseCursor: WidgetStateMouseCursor.FromMap(
                [
                    new(WidgetState.Disabled, SystemMouseCursors.Forbidden),
                    new(WidgetState.Focused, SystemMouseCursors.Grab),
                    new(WidgetState.Selected, SystemMouseCursors.Click),
                    new(WidgetStatesConstraint.Any, SystemMouseCursors.Basic),
                ]),
                focusNode: focusNode,
                label: new Text("Chip"),
                onSelected: enabled ? _ => { } : null)));
        }

        // Unfocused case.
        tester.PumpWidget(BuildChip(enabled: true));
        TestGesture gesture1 = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture1.AddPointer(location: tester.GetCenter(Find.Text("Chip")));
        tester.Pump();
        gesture1.MoveTo(tester.GetCenter(Find.Text("Chip")));
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture1));

        // Focused case.
        focusNode.RequestFocus();
        tester.Pump();
        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor(gesture1));

        // Disabled case.
        tester.PumpWidget(BuildChip(enabled: false));
        Assert.Equal(SystemMouseCursors.Forbidden, ActiveCursor(gesture1));
    }

    [Fact(DisplayName = "InputChip does not crash at zero area")]
    public void InputChipDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        void TestChip(Widget chip)
        {
            tester.PumpWidget(
                new MaterialApp(home: new Scaffold(body: new Center(child: SizedBox.Shrink(child: chip)))));
            Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<InputChip>()));
        }

        TestChip(new InputChip(label: new Text("X")));
        TestChip(new InputChip(label: new Text("X"), avatar: new CircleAvatar(child: new Text("A"))));
        TestChip(new InputChip(label: new Text("X"), onDeleted: () => { }));
    }

    private static Widget WrapForChip(
        Widget child,
        TextDirection textDirection = TextDirection.Ltr,
        double textScaleFactor = 1.0,
        ThemeData? theme = null)
    {
        return new MaterialApp(
            theme: theme,
            home: new Directionality(
                textDirection: textDirection,
                child: MediaQuery.WithClampedTextScaling(
                    minScaleFactor: textScaleFactor,
                    maxScaleFactor: textScaleFactor,
                    child: new Material.Material(child: child))));
    }

    private static Widget SelectedInputChip(Color? checkmarkColor = null, bool enabled = false)
    {
        return new InputChip(
            label: new Text("InputChip"),
            selected: true,
            isEnabled: enabled,
            onSelected: enabled ? _ => { } : null,
            showCheckmark: true,
            checkmarkColor: checkmarkColor);
    }

    private static void PumpCheckmarkChip(
        FrameworkDartTester tester,
        Widget chip,
        Color? themeColor = null,
        ThemeData? theme = null)
    {
        tester.PumpWidget(WrapForChip(
            theme: theme,
            child: new Builder(builder: context =>
            {
                ChipThemeData chipTheme = ChipTheme.Of(context);
                return new ChipTheme(
                    data: themeColor is null ? chipTheme : chipTheme.CopyWith(checkmarkColor: themeColor),
                    child: chip);
            })));
    }

    private static void ExpectCheckmarkColor(Finder finder, Color color)
    {
        PaintAssert.Paints(
            finder,
            PaintPattern.Paints
                .Path()
                .RRect()
                .Path(color: color));
    }

    private static RenderBox GetMaterialBox(FrameworkDartTester tester)
    {
        return tester.FirstRenderObject<RenderBox>(Find.Descendant(
            of: Find.ByType<InputChip>(),
            matching: Find.ByType<CustomPaint>()));
    }

    private static Material.Material GetMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<InputChip>(),
            matching: Find.ByType<Material.Material>()));
    }

    private static IconThemeData GetIconData(FrameworkDartTester tester)
    {
        IconTheme iconTheme = tester.FirstWidget<IconTheme>(Find.Descendant(
            of: Find.ByType<RawChip>(),
            matching: Find.ByType<IconTheme>()));
        return iconTheme.Data;
    }

    private static void CheckChipMaterialClipBehavior(FrameworkDartTester tester, Clip clipBehavior)
    {
        IEnumerable<Material.Material> materials = tester.WidgetList<Material.Material>(
            Find.ByType<Material.Material>());
        // There should be two Material widgets, first Material is from the "_wrapForChip" and
        // last Material is from the "RawChip".
        Assert.Equal(2, materials.Count());
        // The last Material from `RawChip` should have the clip behavior.
        Assert.Equal(clipBehavior, materials.Last().ClipBehavior);
    }

    private static Finder FindTooltipContainer(string tooltipText)
    {
        return Find.Ancestor(of: Find.Text(tooltipText), matching: Find.ByType<Container>());
    }
}
