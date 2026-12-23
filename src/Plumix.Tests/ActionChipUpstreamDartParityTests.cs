using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/action_chip_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ActionChipUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Material2 - ActionChip defaults")]
    public void Material2ActionChipDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        string label = "action chip";

        // Test enabled ActionChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: new ActionChip(
                onPressed: () => { },
                label: new Text(label))))));

        // Test default chip size.
        Assert.Equal(new Size(178.0, 48.0), tester.GetSize(Find.ByType<ActionChip>()));
        // Test default label style.
        Assert.Equal(theme.TextTheme.BodyLarge!.Color!.WithAlpha(0xde), GetLabelStyle(tester, label).Style.Color);

        Material.Material chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(MaterialColors.Black, chipMaterial.ShadowColor);
        Assert.Equal(new StadiumBorder(), chipMaterial.Shape);

        var decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(MaterialColors.Black.WithAlpha(0x1f), decoration.Color);

        // Test disabled ActionChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new ActionChip(label: new Text(label)))));
        tester.PumpAndSettle();

        chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(MaterialColors.Black, chipMaterial.ShadowColor);
        Assert.Equal(new StadiumBorder(), chipMaterial.Shape);

        decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(MaterialColors.Black38, decoration.Color);
    }

    [Fact(DisplayName = "Material3 - ActionChip defaults")]
    public void Material3ActionChipDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        string label = "action chip";

        // Test enabled ActionChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: new ActionChip(
                onPressed: () => { },
                label: new Text(label))))));

        // Test default chip size.
        Near(new Size(189.1, 48.0), tester.GetSize(Find.ByType<ActionChip>()), 0.01);
        // Test default label style.
        Assert.Equal(theme.ColorScheme.OnSurface.Value, GetLabelStyle(tester, label).Style.Color!.Value);

        Material.Material chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(MaterialColors.Transparent, chipMaterial.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, chipMaterial.SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(
                borderRadius: BorderRadius.All(Radius.Circular(8.0)),
                side: new BorderSide(color: theme.ColorScheme.OutlineVariant)),
            chipMaterial.Shape);

        var decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Null(decoration.Color);

        // Test disabled ActionChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new ActionChip(label: new Text(label)))));
        tester.PumpAndSettle();

        chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(MaterialColors.Transparent, chipMaterial.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, chipMaterial.SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(
                borderRadius: BorderRadius.All(Radius.Circular(8.0)),
                side: new BorderSide(color: theme.ColorScheme.OnSurface.WithOpacity(0.12))),
            chipMaterial.Shape);

        decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Null(decoration.Color);
    }

    [Fact(DisplayName = "Material3 - ActionChip.elevated defaults")]
    public void Material3ActionChipElevatedDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        string label = "action chip";

        // Test enabled ActionChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: ActionChip.Elevated(
                onPressed: () => { },
                label: new Text(label))))));

        // Test default chip size.
        Near(new Size(189.1, 48.0), tester.GetSize(Find.ByType<ActionChip>()), 0.01);
        // Test default label style.
        Assert.Equal(theme.ColorScheme.OnSurface.Value, GetLabelStyle(tester, label).Style.Color!.Value);

        Material.Material chipMaterial = GetMaterial(tester);
        Assert.Equal(1.0, chipMaterial.Elevation);
        Assert.Equal(theme.ColorScheme.Shadow, chipMaterial.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, chipMaterial.SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(
                borderRadius: BorderRadius.All(Radius.Circular(8.0)),
                side: new BorderSide(color: MaterialColors.Transparent)),
            chipMaterial.Shape);

        var decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(theme.ColorScheme.SurfaceContainerLow, decoration.Color);

        // Test disabled ActionChip.elevated defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: ActionChip.Elevated(label: new Text(label)))));
        tester.PumpAndSettle();

        chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(theme.ColorScheme.Shadow, chipMaterial.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, chipMaterial.SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(
                borderRadius: BorderRadius.All(Radius.Circular(8.0)),
                side: new BorderSide(color: MaterialColors.Transparent)),
            chipMaterial.Shape);

        decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.12), decoration.Color);
    }

    [Fact(DisplayName = "ActionChip.color resolves material states")]
    public void ActionChipColorResolvesMaterialStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var disabledColor = new Color(0xff00ff00);
        var backgroundColor = new Color(0xff0000ff);
        WidgetStateProperty<Color?> color = WidgetStateProperty<Color?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return disabledColor;
            }
            return backgroundColor;
        });
        Widget BuildApp(bool enabled, bool selected)
        {
            return WrapForChip(child: new Column(children: [
                new ActionChip(onPressed: enabled ? () => { } : null, color: color, label: new Text("ActionChip")),
                ActionChip.Elevated(
                    onPressed: enabled ? () => { } : null,
                    color: color,
                    label: new Text("ActionChip.elevated"))
            ]));
        }

        // Test enabled state.
        tester.PumpWidget(BuildApp(enabled: true, selected: false));

        // Enabled ActionChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: backgroundColor));
        // Enabled elevated ActionChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: backgroundColor));

        // Test disabled state.
        tester.PumpWidget(BuildApp(enabled: false, selected: false));
        tester.PumpAndSettle();

        // Disabled ActionChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: disabledColor));
        // Disabled elevated ActionChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: disabledColor));
    }

    [Fact(DisplayName = "ActionChip uses provided state color properties")]
    public void ActionChipUsesProvidedStateColorProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var disabledColor = new Color(0xff00ff00);
        var backgroundColor = new Color(0xff0000ff);
        Widget BuildApp(bool enabled, bool selected)
        {
            return WrapForChip(child: new Column(children: [
                new ActionChip(
                    onPressed: enabled ? () => { } : null,
                    disabledColor: disabledColor,
                    backgroundColor: backgroundColor,
                    label: new Text("ActionChip")),
                ActionChip.Elevated(
                    onPressed: enabled ? () => { } : null,
                    disabledColor: disabledColor,
                    backgroundColor: backgroundColor,
                    label: new Text("ActionChip.elevated"))
            ]));
        }

        // Test enabled state.
        tester.PumpWidget(BuildApp(enabled: true, selected: false));

        // Enabled ActionChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: backgroundColor));
        // Enabled elevated ActionChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: backgroundColor));

        // Test disabled state.
        tester.PumpWidget(BuildApp(enabled: false, selected: false));
        tester.PumpAndSettle();

        // Disabled ActionChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: disabledColor));
        // Disabled elevated ActionChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: disabledColor));
    }

    [Fact(DisplayName = "ActionChip can be tapped")]
    public void ActionChipCanBeTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new ActionChip(
            onPressed: () => { },
            label: new Text("action chip")))));

        tester.Tap(Find.ByType<ActionChip>());
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "ActionChip clipBehavior properly passes through to the Material")]
    public void ActionChipClipBehaviorProperlyPassesThroughToTheMaterial()
    {
        using FrameworkDartTester tester = CreateTester();
        var label = new Text("label");
        tester.PumpWidget(WrapForChip(child: new ActionChip(label: label, onPressed: () => { })));
        CheckChipMaterialClipBehavior(tester, Clip.None);

        tester.PumpWidget(WrapForChip(child: new ActionChip(
            label: label,
            clipBehavior: Clip.AntiAlias,
            onPressed: () => { })));
        CheckChipMaterialClipBehavior(tester, Clip.AntiAlias);
    }

    [Fact(DisplayName = "ActionChip uses provided iconTheme")]
    public void ActionChipUsesProvidedIconTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildChip(IconThemeData? iconTheme = null)
        {
            return new MaterialApp(home: new Material.Material(child: new ActionChip(
                iconTheme: iconTheme,
                avatar: new Icon(Icons.Add),
                onPressed: () => { },
                label: new Text("action chip"))));
        }

        // Test default icon theme.
        tester.PumpWidget(BuildChip());

        Assert.Equal(new ThemeData().ColorScheme.Primary, GetIconData(tester).Color);

        // Test provided icon theme.
        tester.PumpWidget(BuildChip(iconTheme: new IconThemeData(Color: new Color(0xff00ff00))));

        Assert.Equal(new Color(0xff00ff00), GetIconData(tester).Color);
    }

    [Fact(DisplayName = "ActionChip avatar layout constraints can be customized")]
    public void ActionChipAvatarLayoutConstraintsCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        double border = 1.0;
        double iconSize = 18.0;
        double labelPadding = 8.0;
        double padding = 8.0;
        var labelSize = new Size(100, 100);

        Widget BuildChip(BoxConstraints? avatarBoxConstraints = null)
        {
            return WrapForChip(child: new Center(child: new ActionChip(
                avatarBoxConstraints: avatarBoxConstraints,
                avatar: new Icon(Icons.Favorite),
                label: new Container(
                    width: labelSize.Width,
                    height: labelSize.Width,
                    color: new Color(0xFFFF0000)))));
        }

        // Test default avatar layout constraints.
        tester.PumpWidget(BuildChip());

        Assert.Equal(234.0, tester.GetSize(Find.ByType<ActionChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<ActionChip>()).Height);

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

        Assert.Equal(152.0, tester.GetSize(Find.ByType<ActionChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<ActionChip>()).Height);

        // Calculate the distance between avatar and chip edges.
        chipTopLeft = tester.GetTopLeft(Find.ByWidget(GetMaterial(tester)));
        Assert.Equal(avatarCenter.Dx - (iconSize / 2) - padding - border, chipTopLeft.Dx);
        Assert.Equal(avatarCenter.Dy - (labelSize.Width / 2) - padding - border, chipTopLeft.Dy);

        // Calculate the distance between avatar and label.
        labelTopLeft = tester.GetTopLeft(Find.ByType<Container>());
        Assert.Equal(avatarCenter.Dx + (iconSize / 2) + labelPadding, labelTopLeft.Dx);
    }

    [Fact(DisplayName = "ActionChip.chipAnimationStyle is passed to RawChip")]
    public void ActionChipChipAnimationStyleIsPassedToRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipAnimationStyle = new ChipAnimationStyle(
            EnableAnimation: new AnimationStyle(Duration: Durations.Extralong4),
            SelectAnimation: AnimationStyle.NoAnimation);

        tester.PumpWidget(WrapForChip(child: new Center(child: new ActionChip(
            chipAnimationStyle: chipAnimationStyle,
            label: new Text("ActionChip")))));

        Assert.Equal(chipAnimationStyle, tester.Widget<RawChip>(Find.ByType<RawChip>()).ChipAnimationStyle);
    }

    [Fact(DisplayName = "Elevated ActionChip.chipAnimationStyle is passed to RawChip")]
    public void ElevatedActionChipChipAnimationStyleIsPassedToRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipAnimationStyle = new ChipAnimationStyle(
            EnableAnimation: new AnimationStyle(Duration: Durations.Extralong4),
            SelectAnimation: AnimationStyle.NoAnimation);

        tester.PumpWidget(WrapForChip(child: new Center(child: ActionChip.Elevated(
            chipAnimationStyle: chipAnimationStyle,
            label: new Text("ActionChip")))));

        Assert.Equal(chipAnimationStyle, tester.Widget<RawChip>(Find.ByType<RawChip>()).ChipAnimationStyle);
    }

    [DebugOnlyFact(DisplayName = "ActionChip has expected default mouse cursor on hover")]
    public void ActionChipHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(WrapForChip(child: new Center(child: new ActionChip(
            label: new Text("Chip"),
            onPressed: () => { }))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(10, 10));
        tester.Pump();

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Offset chip = tester.GetCenter(Find.Text("Chip"));
        gesture.MoveTo(chip);
        tester.Pump();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "ActionChip mouse cursor behavior")]
    public void ActionChipMouseCursorBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        SystemMouseCursor customCursor = SystemMouseCursors.Grab;

        tester.PumpWidget(WrapForChip(child: new Center(child: new ActionChip(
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
            return WrapForChip(child: new Center(child: new ActionChip(
                mouseCursor: WidgetStateMouseCursor.FromMap(
                [
                    new(WidgetState.Disabled, SystemMouseCursors.Forbidden),
                    new(WidgetState.Focused, SystemMouseCursors.Grab),
                    new(WidgetStatesConstraint.Any, SystemMouseCursors.Basic),
                ]),
                focusNode: focusNode,
                label: new Text("Chip"),
                onPressed: enabled ? () => { } : null)));
        }

        tester.PumpWidget(BuildChip(enabled: true));

        // Unfocused case.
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

    [Fact(DisplayName = "ActionChip renders at zero area")]
    public void ActionChipRendersAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(
                    child: SizedBox.Shrink(child: new Scaffold(body: new ActionChip(label: new Text("X")))))));
        Finder xText = Find.Text("X");
        Assert.True(tester.GetSize(xText).IsEmpty);
    }

    private static Widget WrapForChip(
        Widget child,
        TextDirection textDirection = TextDirection.Ltr,
        TextScaler? textScaler = null,
        Brightness brightness = Brightness.Light)
    {
        TextScaler textScalerValue = textScaler ?? TextScaler.NoScaling;
        return new MaterialApp(
            theme: new ThemeData(brightness: brightness),
            home: new Directionality(
                textDirection: textDirection,
                child: new MediaQuery(
                    data: new MediaQueryData(TextScaler: textScalerValue),
                    child: new Material.Material(child: child))));
    }

    private static RenderBox GetMaterialBox(FrameworkDartTester tester, Finder type)
    {
        return tester.FirstRenderObject<RenderBox>(Find.Descendant(of: type, matching: Find.ByType<CustomPaint>()));
    }

    private static Material.Material GetMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<ActionChip>(),
            matching: Find.ByType<Material.Material>()));
    }

    private static IconThemeData GetIconData(FrameworkDartTester tester)
    {
        IconTheme iconTheme = tester.FirstWidget<IconTheme>(Find.Descendant(
            of: Find.ByType<RawChip>(),
            matching: Find.ByType<IconTheme>()));
        return iconTheme.Data;
    }

    private static DefaultTextStyle GetLabelStyle(FrameworkDartTester tester, string labelText)
    {
        return tester.Widget<DefaultTextStyle>(Find.Ancestor(
            of: Find.Text(labelText),
            matching: Find.ByType<DefaultTextStyle>()).First);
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
}
