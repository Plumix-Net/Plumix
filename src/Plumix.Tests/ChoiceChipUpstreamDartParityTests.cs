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

// Dart parity source: material_ui/test/choice_chip_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ChoiceChipUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Material2 - ChoiceChip defaults")]
    public void Material2ChoiceChipDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        string label = "choice chip";

        // Test enabled ChoiceChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: new ChoiceChip(
                selected: false,
                onSelected: _ => { },
                label: new Text(label))))));

        // Test default chip size.
        Assert.Equal(new Size(178.0, 48.0), tester.GetSize(Find.ByType<ChoiceChip>()));
        // Test default label style.
        Assert.Equal(theme.TextTheme.BodyLarge!.Color!.WithAlpha(0xde), GetLabelStyle(tester, label).Style.Color);

        Material.Material chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(MaterialColors.Black, chipMaterial.ShadowColor);
        Assert.Equal(new StadiumBorder(), chipMaterial.Shape);

        var decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(MaterialColors.Black.WithAlpha(0x1f), decoration.Color);

        // Test disabled ChoiceChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new ChoiceChip(selected: false, label: new Text(label)))));
        tester.PumpAndSettle();

        chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(MaterialColors.Black, chipMaterial.ShadowColor);
        Assert.Equal(new StadiumBorder(), chipMaterial.Shape);

        decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(MaterialColors.Black38, decoration.Color);

        // Test selected enabled ChoiceChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new ChoiceChip(
                selected: true,
                onSelected: _ => { },
                label: new Text(label)))));
        tester.PumpAndSettle();

        chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(MaterialColors.Black, chipMaterial.ShadowColor);
        Assert.Equal(new StadiumBorder(), chipMaterial.Shape);

        decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(MaterialColors.Black.WithAlpha(0x3d), decoration.Color);

        // Test selected disabled ChoiceChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new ChoiceChip(selected: true, label: new Text(label)))));
        tester.PumpAndSettle();

        chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(MaterialColors.Black, chipMaterial.ShadowColor);
        Assert.Equal(new StadiumBorder(), chipMaterial.Shape);

        decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(MaterialColors.Black.WithAlpha(0x3d), decoration.Color);
    }

    [Fact(DisplayName = "Material3 - ChoiceChip defaults")]
    public void Material3ChoiceChipDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        string label = "choice chip";

        // Test enabled ChoiceChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: new ChoiceChip(
                selected: false,
                onSelected: _ => { },
                label: new Text(label))))));

        // Test default chip size.
        Near(new Size(189.1, 48.0), tester.GetSize(Find.ByType<ChoiceChip>()), 0.01);
        // Test default label style.
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant.Value, GetLabelStyle(tester, label).Style.Color!.Value);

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

        // Test disabled ChoiceChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new ChoiceChip(selected: false, label: new Text(label)))));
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

        // Test selected enabled ChoiceChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new ChoiceChip(
                selected: true,
                onSelected: _ => { },
                label: new Text(label)))));
        tester.PumpAndSettle();

        chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Null(chipMaterial.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, chipMaterial.SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(
                borderRadius: BorderRadius.All(Radius.Circular(8.0)),
                side: new BorderSide(color: MaterialColors.Transparent)),
            chipMaterial.Shape);

        decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(theme.ColorScheme.SecondaryContainer, decoration.Color);

        // Test selected disabled ChoiceChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new ChoiceChip(selected: true, label: new Text(label)))));
        tester.PumpAndSettle();

        chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Null(chipMaterial.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, chipMaterial.SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(
                borderRadius: BorderRadius.All(Radius.Circular(8.0)),
                side: new BorderSide(color: MaterialColors.Transparent)),
            chipMaterial.Shape);

        decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.12), decoration.Color);
    }

    [Fact(DisplayName = "Material3 - ChoiceChip.elevated defaults")]
    public void Material3ChoiceChipElevatedDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        string label = "choice chip";

        // Test enabled ChoiceChip.elevated defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: ChoiceChip.Elevated(
                selected: false,
                onSelected: _ => { },
                label: new Text(label))))));

        // Test default chip size.
        Near(new Size(189.1, 48.0), tester.GetSize(Find.ByType<ChoiceChip>()), 0.01);
        // Test default label style.
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant.Value, GetLabelStyle(tester, label).Style.Color!.Value);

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

        // Test disabled ChoiceChip.elevated defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: ChoiceChip.Elevated(selected: false, label: new Text(label)))));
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

        // Test selected enabled ChoiceChip.elevated defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: ChoiceChip.Elevated(
                selected: true,
                onSelected: _ => { },
                label: new Text(label)))));
        tester.PumpAndSettle();

        chipMaterial = GetMaterial(tester);
        Assert.Equal(1.0, chipMaterial.Elevation);
        Assert.Null(chipMaterial.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, chipMaterial.SurfaceTintColor);
        Assert.Equal(
            new RoundedRectangleBorder(
                borderRadius: BorderRadius.All(Radius.Circular(8.0)),
                side: new BorderSide(color: MaterialColors.Transparent)),
            chipMaterial.Shape);

        decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(theme.ColorScheme.SecondaryContainer, decoration.Color);

        // Test selected disabled ChoiceChip.elevated defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: ChoiceChip.Elevated(selected: false, label: new Text(label)))));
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

    [Fact(DisplayName = "ChoiceChip.color resolves material states")]
    public void ChoiceChipColorResolvesMaterialStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var disabledSelectedColor = new Color(0xffffff00);
        var disabledColor = new Color(0xff00ff00);
        var backgroundColor = new Color(0xff0000ff);
        var selectedColor = new Color(0xffff0000);
        WidgetStateProperty<Color?> color = WidgetStateProperty<Color?>.ResolveWith(states =>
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
        });
        Widget BuildApp(bool enabled, bool selected)
        {
            return WrapForChip(child: new Column(children: [
                new ChoiceChip(
                    onSelected: enabled ? _ => { } : null,
                    selected: selected,
                    color: color,
                    label: new Text("ChoiceChip")),
                ChoiceChip.Elevated(
                    onSelected: enabled ? _ => { } : null,
                    selected: selected,
                    color: color,
                    label: new Text("ChoiceChip.elevated"))
            ]));
        }

        // Test enabled state.
        tester.PumpWidget(BuildApp(enabled: true, selected: false));

        // Enabled ChoiceChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: backgroundColor));
        // Enabled elevated ChoiceChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: backgroundColor));

        // Test disabled state.
        tester.PumpWidget(BuildApp(enabled: false, selected: false));
        tester.PumpAndSettle();

        // Disabled ChoiceChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: disabledColor));
        // Disabled elevated ChoiceChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: disabledColor));

        // Test enabled & selected state.
        tester.PumpWidget(BuildApp(enabled: true, selected: true));
        tester.PumpAndSettle();

        // Enabled & selected ChoiceChip should have the provided selectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: selectedColor));
        // Enabled & selected elevated ChoiceChip should have the provided selectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: selectedColor));

        // Test disabled & selected state.
        tester.PumpWidget(BuildApp(enabled: false, selected: true));
        tester.PumpAndSettle();

        // Disabled & selected ChoiceChip should have the provided disabledSelectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: disabledSelectedColor));
        // Disabled & selected elevated ChoiceChip should have the provided disabledSelectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: disabledSelectedColor));
    }

    [Fact(DisplayName = "ChoiceChip uses provided state color properties")]
    public void ChoiceChipUsesProvidedStateColorProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var disabledColor = new Color(0xff00ff00);
        var backgroundColor = new Color(0xff0000ff);
        var selectedColor = new Color(0xffff0000);
        Widget BuildApp(bool enabled, bool selected)
        {
            return WrapForChip(child: new Column(children: [
                new ChoiceChip(
                    onSelected: enabled ? _ => { } : null,
                    selected: selected,
                    disabledColor: disabledColor,
                    backgroundColor: backgroundColor,
                    selectedColor: selectedColor,
                    label: new Text("ChoiceChip")),
                ChoiceChip.Elevated(
                    onSelected: enabled ? _ => { } : null,
                    selected: selected,
                    disabledColor: disabledColor,
                    backgroundColor: backgroundColor,
                    selectedColor: selectedColor,
                    label: new Text("ChoiceChip.elevated"))
            ]));
        }

        // Test enabled chips.
        tester.PumpWidget(BuildApp(enabled: true, selected: false));

        // Enabled ChoiceChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: backgroundColor));
        // Enabled elevated ChoiceChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: backgroundColor));

        // Test disabled chips.
        tester.PumpWidget(BuildApp(enabled: false, selected: false));
        tester.PumpAndSettle();

        // Disabled ChoiceChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: disabledColor));
        // Disabled elevated ChoiceChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: disabledColor));

        // Test enabled & selected chips.
        tester.PumpWidget(BuildApp(enabled: true, selected: true));
        tester.PumpAndSettle();

        // Enabled & selected ChoiceChip should have the provided selectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: selectedColor));
        // Enabled & selected elevated ChoiceChip should have the provided selectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: selectedColor));
    }

    [Fact(DisplayName = "ChoiceChip can be tapped")]
    public void ChoiceChipCanBeTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new ChoiceChip(
            selected: false,
            label: new Text("choice chip")))));

        tester.Tap(Find.ByType<ChoiceChip>());
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "ChoiceChip clipBehavior properly passes through to the Material")]
    public void ChoiceChipClipBehaviorProperlyPassesThroughToTheMaterial()
    {
        using FrameworkDartTester tester = CreateTester();
        var label = new Text("label");
        tester.PumpWidget(WrapForChip(child: new ChoiceChip(label: label, selected: false)));
        CheckChipMaterialClipBehavior(tester, Clip.None);

        tester.PumpWidget(WrapForChip(child: new ChoiceChip(
            label: label,
            selected: false,
            clipBehavior: Clip.AntiAlias)));
        CheckChipMaterialClipBehavior(tester, Clip.AntiAlias);
    }

    [Fact(DisplayName = "ChoiceChip passes iconTheme property to RawChip")]
    public void ChoiceChipPassesIconThemePropertyToRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        var iconTheme = new IconThemeData(Color: MaterialColors.Red);
        tester.PumpWidget(WrapForChip(child: new ChoiceChip(
            label: new Text("Test"),
            selected: true,
            iconTheme: iconTheme)));
        RawChip rawChip = tester.Widget<RawChip>(Find.ByType<RawChip>());
        Assert.Equal(iconTheme, rawChip.IconTheme);
    }

    [Fact(DisplayName = "ChoiceChip passes showCheckmark from ChipTheme to RawChip")]
    public void ChoiceChipPassesShowCheckmarkFromChipThemeToRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        bool showCheckmark = false;
        tester.PumpWidget(WrapForChip(child: new ChipTheme(
            data: new ChipThemeData(ShowCheckmark: showCheckmark),
            child: new ChoiceChip(label: new Text("Test"), selected: true))));
        RawChip rawChip = tester.Widget<RawChip>(Find.ByType<RawChip>());
        Assert.Equal(showCheckmark, rawChip.ShowCheckmark);
    }

    [Fact(DisplayName = "ChoiceChip passes checkmark properties to RawChip")]
    public void ChoiceChipPassesCheckmarkPropertiesToRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        bool showCheckmark = false;
        var checkmarkColor = new Color(0xff0000ff);
        tester.PumpWidget(WrapForChip(child: new ChoiceChip(
            label: new Text("Test"),
            selected: true,
            showCheckmark: showCheckmark,
            checkmarkColor: checkmarkColor)));
        RawChip rawChip = tester.Widget<RawChip>(Find.ByType<RawChip>());
        Assert.Equal(showCheckmark, rawChip.ShowCheckmark);
        Assert.Equal(checkmarkColor, rawChip.CheckmarkColor);
    }

    [Fact(DisplayName = "ChoiceChip uses provided iconTheme")]
    public void ChoiceChipUsesProvidedIconTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();

        Widget BuildChip(IconThemeData? iconTheme = null)
        {
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(child: new ChoiceChip(
                    iconTheme: iconTheme,
                    avatar: new Icon(Icons.Add),
                    label: new Text("Test"),
                    selected: false,
                    onSelected: _ => { })));
        }

        // Test default icon theme.
        tester.PumpWidget(BuildChip());

        Assert.Equal(theme.ColorScheme.Primary, GetIconData(tester).Color);

        // Test provided icon theme.
        tester.PumpWidget(BuildChip(iconTheme: new IconThemeData(Color: new Color(0xff00ff00))));

        Assert.Equal(new Color(0xff00ff00), GetIconData(tester).Color);
    }

    [Fact(DisplayName = "ChoiceChip avatar layout constraints can be customized")]
    public void ChoiceChipAvatarLayoutConstraintsCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        double border = 1.0;
        double iconSize = 18.0;
        double labelPadding = 8.0;
        double padding = 8.0;
        var labelSize = new Size(100, 100);

        Widget BuildChip(BoxConstraints? avatarBoxConstraints = null)
        {
            return WrapForChip(child: new Center(child: new ChoiceChip(
                avatarBoxConstraints: avatarBoxConstraints,
                avatar: new Icon(Icons.Favorite),
                label: new Container(width: labelSize.Width, height: labelSize.Width, color: new Color(0xFFFF0000)),
                selected: false)));
        }

        // Test default avatar layout constraints.
        tester.PumpWidget(BuildChip());

        Assert.Equal(234.0, tester.GetSize(Find.ByType<ChoiceChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<ChoiceChip>()).Height);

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

        Assert.Equal(152.0, tester.GetSize(Find.ByType<ChoiceChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<ChoiceChip>()).Height);

        // Calculate the distance between avatar and chip edges.
        chipTopLeft = tester.GetTopLeft(Find.ByWidget(GetMaterial(tester)));
        Assert.Equal(avatarCenter.Dx - (iconSize / 2) - padding - border, chipTopLeft.Dx);
        Assert.Equal(avatarCenter.Dy - (labelSize.Width / 2) - padding - border, chipTopLeft.Dy);

        // Calculate the distance between avatar and label.
        labelTopLeft = tester.GetTopLeft(Find.ByType<Container>());
        Assert.Equal(avatarCenter.Dx + (iconSize / 2) + labelPadding, labelTopLeft.Dx);
    }

    [Fact(DisplayName = "ChoiceChip.chipAnimationStyle is passed to RawChip")]
    public void ChoiceChipChipAnimationStyleIsPassedToRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipAnimationStyle = new ChipAnimationStyle(
            EnableAnimation: new AnimationStyle(Duration: Durations.Extralong4),
            SelectAnimation: AnimationStyle.NoAnimation);

        tester.PumpWidget(WrapForChip(child: new Center(child: new ChoiceChip(
            chipAnimationStyle: chipAnimationStyle,
            selected: true,
            label: new Text("ChoiceChip")))));

        Assert.Equal(chipAnimationStyle, tester.Widget<RawChip>(Find.ByType<RawChip>()).ChipAnimationStyle);
    }

    [Fact(DisplayName = "Elevated ChoiceChip.chipAnimationStyle is passed to RawChip")]
    public void ElevatedChoiceChipChipAnimationStyleIsPassedToRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipAnimationStyle = new ChipAnimationStyle(
            EnableAnimation: new AnimationStyle(Duration: Durations.Extralong4),
            SelectAnimation: AnimationStyle.NoAnimation);

        tester.PumpWidget(WrapForChip(child: new Center(child: ChoiceChip.Elevated(
            chipAnimationStyle: chipAnimationStyle,
            selected: true,
            label: new Text("ChoiceChip")))));

        Assert.Equal(chipAnimationStyle, tester.Widget<RawChip>(Find.ByType<RawChip>()).ChipAnimationStyle);
    }

    [DebugOnlyFact(DisplayName = "ChoiceChip has expected default mouse cursor on hover")]
    public void ChoiceChipHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(WrapForChip(child: new Center(child: new ChoiceChip(
            selected: false,
            label: new Text("Chip"),
            onSelected: _ => { }))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(10, 10));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Offset chip = tester.GetCenter(Find.ByType<ChoiceChip>());
        gesture.MoveTo(chip);
        tester.Pump();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "ChoiceChip mouse cursor behavior")]
    public void ChoiceChipMouseCursorBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        SystemMouseCursor customCursor = SystemMouseCursors.Grab;

        tester.PumpWidget(WrapForChip(child: new Center(child: new ChoiceChip(
            selected: false,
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
            return WrapForChip(child: new Center(child: new ChoiceChip(
                mouseCursor: WidgetStateMouseCursor.FromMap(
                [
                    new(WidgetState.Disabled, SystemMouseCursors.Forbidden),
                    new(WidgetState.Focused, SystemMouseCursors.Grab),
                    new(WidgetState.Selected, SystemMouseCursors.Click),
                    new(WidgetStatesConstraint.Any, SystemMouseCursors.Basic),
                ]),
                focusNode: focusNode,
                label: new Text("Chip"),
                onSelected: enabled ? _ => { } : null,
                selected: false)));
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

    [Fact(DisplayName = "ChoiceChip renders at zero area")]
    public void ChoiceChipRendersAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new Scaffold(
            body: new ChoiceChip(
            label: new Text("X"),
            selected: true))))));
        Finder xText = Find.Text("X");
        Assert.True(tester.GetSize(xText).IsEmpty);
    }

    private static RenderBox GetMaterialBox(FrameworkDartTester tester, Finder type)
    {
        return tester.FirstRenderObject<RenderBox>(Find.Descendant(of: type, matching: Find.ByType<CustomPaint>()));
    }

    private static Material.Material GetMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<ChoiceChip>(),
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

    private static Widget WrapForChip(
        Widget child,
        TextDirection textDirection = TextDirection.Ltr,
        TextScaler? textScaler = null,
        Brightness brightness = Brightness.Light,
        bool? useMaterial3 = null)
    {
        TextScaler textScalerValue = textScaler ?? TextScaler.NoScaling;
        return new MaterialApp(
            theme: new ThemeData(brightness: brightness, useMaterial3: useMaterial3),
            home: new Directionality(
                textDirection: textDirection,
                child: new MediaQuery(
                    data: new MediaQueryData(TextScaler: textScalerValue),
                    child: new Material.Material(child: child))));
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
