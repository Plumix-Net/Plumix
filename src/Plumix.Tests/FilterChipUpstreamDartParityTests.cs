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

// Dart parity source: material_ui/test/filter_chip_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class FilterChipUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Material2 - FilterChip defaults")]
    public void Material2FilterChipDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        string label = "filter chip";

        // Test enabled FilterChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: new FilterChip(
                onSelected: _ => { },
                label: new Text(label))))));

        // Test default chip size.
        Assert.Equal(new Size(178.0, 48.0), tester.GetSize(Find.ByType<FilterChip>()));

        // Test default label style.
        Assert.Equal(theme.TextTheme.BodyLarge!.Color!.WithAlpha(0xde), GetLabelStyle(tester, label).Style.Color);

        Material.Material chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(MaterialColors.Black, chipMaterial.ShadowColor);
        Assert.Equal(new StadiumBorder(), chipMaterial.Shape);

        var decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(MaterialColors.Black.WithAlpha(0x1f), decoration.Color);

        // Test disabled FilterChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new FilterChip(onSelected: null, label: new Text(label)))));
        tester.PumpAndSettle();

        chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(MaterialColors.Black, chipMaterial.ShadowColor);
        Assert.Equal(new StadiumBorder(), chipMaterial.Shape);

        decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(MaterialColors.Black38, decoration.Color);

        // Test selected enabled FilterChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new FilterChip(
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

        // Test selected disabled FilterChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new FilterChip(
                selected: true,
                onSelected: null,
                label: new Text(label)))));
        tester.PumpAndSettle();

        chipMaterial = GetMaterial(tester);
        Assert.Equal(0.0, chipMaterial.Elevation);
        Assert.Equal(MaterialColors.Black, chipMaterial.ShadowColor);
        Assert.Equal(new StadiumBorder(), chipMaterial.Shape);

        decoration = (ShapeDecoration)tester.Widget<Ink>(Find.ByType<Ink>()).Decoration!;
        Assert.Equal(MaterialColors.Black.WithAlpha(0x3d), decoration.Color);
    }

    [Fact(DisplayName = "Material3 - FilterChip defaults")]
    public void Material3FilterChipDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        string label = "filter chip";

        // Test enabled FilterChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: new FilterChip(
                onSelected: _ => { },
                label: new Text(label))))));

        // Test default chip size.
        Near(new Size(189.1, 48.0), tester.GetSize(Find.ByType<FilterChip>()), 0.001);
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

        // Test disabled FilterChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new FilterChip(onSelected: null, label: new Text(label)))));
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

        // Test selected enabled FilterChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new FilterChip(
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

        // Test selected disabled FilterChip defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new FilterChip(
                selected: true,
                onSelected: null,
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
        Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.12), decoration.Color);
    }

    [Fact(DisplayName = "Material3 - FilterChip.elevated defaults")]
    public void Material3FilterChipElevatedDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        string label = "filter chip";

        // Test enabled FilterChip.elevated defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: FilterChip.Elevated(
                onSelected: _ => { },
                label: new Text(label))))));

        // Test default chip size.
        Near(new Size(189.1, 48.0), tester.GetSize(Find.ByType<FilterChip>()), 0.001);
        // Test default label style.
        Assert.Equal(
            theme.ColorScheme.OnSurfaceVariant.Value,
            GetLabelStyle(tester, "filter chip").Style.Color!.Value);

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

        // Test disabled FilterChip.elevated defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: FilterChip.Elevated(onSelected: null, label: new Text(label)))));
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

        // Test selected enabled FilterChip.elevated defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: FilterChip.Elevated(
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

        // Test selected disabled FilterChip.elevated defaults.
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: FilterChip.Elevated(
                selected: true,
                onSelected: null,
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
        Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.12), decoration.Color);
    }

    [Fact(DisplayName = "FilterChip.color resolves material states")]
    public void FilterChipColorResolvesMaterialStates()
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
                new FilterChip(
                    onSelected: enabled ? _ => { } : null,
                    selected: selected,
                    color: color,
                    label: new Text("FilterChip")),
                FilterChip.Elevated(
                    onSelected: enabled ? _ => { } : null,
                    selected: selected,
                    color: color,
                    label: new Text("FilterChip.elevated"))
            ]));
        }

        // Test enabled state.
        tester.PumpWidget(BuildApp(enabled: true, selected: false));

        // Enabled FilterChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: backgroundColor));
        // Enabled elevated FilterChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: backgroundColor));

        // Test disabled state.
        tester.PumpWidget(BuildApp(enabled: false, selected: false));
        tester.PumpAndSettle();

        // Disabled FilterChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: disabledColor));
        // Disabled elevated FilterChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: disabledColor));

        // Test enabled & selected state.
        tester.PumpWidget(BuildApp(enabled: true, selected: true));
        tester.PumpAndSettle();

        // Enabled & selected FilterChip should have the provided selectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: selectedColor));
        // Enabled & selected elevated FilterChip should have the provided selectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: selectedColor));

        // Test disabled & selected state.
        tester.PumpWidget(BuildApp(enabled: false, selected: true));
        tester.PumpAndSettle();

        // Disabled & selected FilterChip should have the provided disabledSelectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: disabledSelectedColor));
        // Disabled & selected elevated FilterChip should have the
        // provided disabledSelectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: disabledSelectedColor));
    }

    [Fact(DisplayName = "FilterChip uses provided state color properties")]
    public void FilterChipUsesProvidedStateColorProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var disabledColor = new Color(0xff00ff00);
        var backgroundColor = new Color(0xff0000ff);
        var selectedColor = new Color(0xffff0000);
        Widget BuildApp(bool enabled, bool selected)
        {
            return WrapForChip(child: new Column(children: [
                new FilterChip(
                    onSelected: enabled ? _ => { } : null,
                    selected: selected,
                    disabledColor: disabledColor,
                    backgroundColor: backgroundColor,
                    selectedColor: selectedColor,
                    label: new Text("FilterChip")),
                FilterChip.Elevated(
                    onSelected: enabled ? _ => { } : null,
                    selected: selected,
                    disabledColor: disabledColor,
                    backgroundColor: backgroundColor,
                    selectedColor: selectedColor,
                    label: new Text("FilterChip.elevated"))
            ]));
        }

        // Test enabled state.
        tester.PumpWidget(BuildApp(enabled: true, selected: false));

        // Enabled FilterChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: backgroundColor));
        // Enabled elevated FilterChip should have the provided backgroundColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: backgroundColor));

        // Test disabled state.
        tester.PumpWidget(BuildApp(enabled: false, selected: false));
        tester.PumpAndSettle();

        // Disabled FilterChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: disabledColor));
        // Disabled elevated FilterChip should have the provided disabledColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: disabledColor));

        // Test enabled & selected state.
        tester.PumpWidget(BuildApp(enabled: true, selected: true));
        tester.PumpAndSettle();

        // Enabled & selected FilterChip should have the provided selectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().First),
            PaintPattern.Paints
                .RRect(color: selectedColor));
        // Enabled & selected elevated FilterChip should have the provided selectedColor.
        PaintAssert.Paints(
            GetMaterialBox(tester, Find.ByType<RawChip>().Last),
            PaintPattern.Paints
                .RRect(color: selectedColor));
    }

    [Fact(DisplayName = "FilterChip can be tapped")]
    public void FilterChipCanBeTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new FilterChip(
            onSelected: _ => { },
            label: new Text("filter chip")))));

        tester.Tap(Find.ByType<FilterChip>());
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Material2 - Filter chip check mark color is determined by platform brightness when light")]
    public void Material2FilterChipCheckMarkColorIsDeterminedByPlatformBrightnessWhenLight()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpCheckmarkChip(tester, chip: SelectedFilterChip(), theme: new ThemeData(useMaterial3: false));

        ExpectCheckmarkColor(Find.ByType<FilterChip>(), MaterialColors.Black.WithAlpha(0xde));
    }

    [Fact(DisplayName = "Material3 - Filter chip check mark color is determined by platform brightness when light")]
    public void Material3FilterChipCheckMarkColorIsDeterminedByPlatformBrightnessWhenLight()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        PumpCheckmarkChip(tester, chip: SelectedFilterChip(), theme: theme);

        ExpectCheckmarkColor(Find.ByType<FilterChip>(), theme.ColorScheme.OnSecondaryContainer);
    }

    [Fact(DisplayName = "Material2 - Filter chip check mark color is determined by platform brightness when dark")]
    public void Material2FilterChipCheckMarkColorIsDeterminedByPlatformBrightnessWhenDark()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpCheckmarkChip(
            tester,
            chip: SelectedFilterChip(),
            theme: new ThemeData(brightness: Brightness.Dark, useMaterial3: false));

        ExpectCheckmarkColor(Find.ByType<FilterChip>(), MaterialColors.White.WithAlpha(0xde));
    }

    [Fact(DisplayName = "Material3 - Filter chip check mark color is determined by platform brightness when dark")]
    public void Material3FilterChipCheckMarkColorIsDeterminedByPlatformBrightnessWhenDark()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(brightness: Brightness.Dark);
        PumpCheckmarkChip(tester, chip: SelectedFilterChip(), theme: theme);

        ExpectCheckmarkColor(Find.ByType<FilterChip>(), theme.ColorScheme.OnSecondaryContainer);
    }

    [Fact(DisplayName = "Filter chip check mark color can be set by the chip theme")]
    public void FilterChipCheckMarkColorCanBeSetByTheChipTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpCheckmarkChip(tester, chip: SelectedFilterChip(), themeColor: new Color(0xff00ff00));

        ExpectCheckmarkColor(Find.ByType<FilterChip>(), new Color(0xff00ff00));
    }

    [Fact(DisplayName = "Filter chip check mark color can be set by the chip constructor")]
    public void FilterChipCheckMarkColorCanBeSetByTheChipConstructor()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpCheckmarkChip(tester, chip: SelectedFilterChip(checkmarkColor: new Color(0xff00ff00)));

        ExpectCheckmarkColor(Find.ByType<FilterChip>(), new Color(0xff00ff00));
    }

    [Fact(DisplayName = "Filter chip check mark color is set by chip constructor even when a theme color is specified")]
    public void FilterChipCheckMarkColorIsSetByChipConstructorEvenWhenAThemeColorIsSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpCheckmarkChip(
            tester,
            chip: SelectedFilterChip(checkmarkColor: new Color(0xffff0000)),
            themeColor: new Color(0xff00ff00));

        ExpectCheckmarkColor(Find.ByType<FilterChip>(), new Color(0xffff0000));
    }

    [Fact(DisplayName = "FilterChip clipBehavior properly passes through to the Material")]
    public void FilterChipClipBehaviorProperlyPassesThroughToTheMaterial()
    {
        using FrameworkDartTester tester = CreateTester();
        var label = new Text("label");
        tester.PumpWidget(WrapForChip(child: new FilterChip(label: label, onSelected: _ => { })));
        CheckChipMaterialClipBehavior(tester, Clip.None);

        tester.PumpWidget(WrapForChip(child: new FilterChip(
            label: label,
            onSelected: _ => { },
            clipBehavior: Clip.AntiAlias)));
        CheckChipMaterialClipBehavior(tester, Clip.AntiAlias);
    }

    [Fact(DisplayName = "Material3 - width should not change with selection")]
    public void Material3WidthShouldNotChangeWithSelection()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression tests for: https://github.com/flutter/flutter/issues/110645
        // For the text "FilterChip" the chip should default to 175 regardless of selection.
        int expectedWidth = 175;

        // Unselected
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new FilterChip(
            label: new Text("FilterChip"),
            showCheckmark: false,
            onSelected: _ => { })))));
        Near(expectedWidth, tester.GetSize(Find.ByType<FilterChip>()).Width);

        // Selected
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new FilterChip(
            label: new Text("FilterChip"),
            showCheckmark: false,
            selected: true,
            onSelected: _ => { })))));
        tester.PumpAndSettle();
        Near(expectedWidth, tester.GetSize(Find.ByType<FilterChip>()).Width);
    }

    [Fact(DisplayName = "FilterChip uses provided iconTheme")]
    public void FilterChipUsesProvidedIconTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();

        Widget BuildChip(IconThemeData? iconTheme = null)
        {
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(child: new FilterChip(
                    iconTheme: iconTheme,
                    avatar: new Icon(Icons.Add),
                    label: new Text("FilterChip"),
                    onSelected: _ => { })));
        }

        // Test default icon theme.
        tester.PumpWidget(BuildChip());

        Assert.Equal(theme.ColorScheme.Primary, GetIconData(tester).Color);

        // Test provided icon theme.
        tester.PumpWidget(BuildChip(iconTheme: new IconThemeData(Color: new Color(0xff00ff00))));

        Assert.Equal(new Color(0xff00ff00), GetIconData(tester).Color);
    }

    [Fact(DisplayName = "Material3 - FilterChip supports delete button")]
    public void Material3FilterChipSupportsDeleteButton()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: new FilterChip(
                onDeleted: () => { },
                onSelected: _ => { },
                label: new Text("FilterChip"))))));

        // Test the chip size with delete button.
        Finds.OneWidget(Find.Text("FilterChip"));
        Near(new Size(195.0, 48.0), tester.GetSize(Find.ByType<FilterChip>()));

        // Test the delete button icon.
        Assert.Equal(new Size(18.0, 18.0), tester.GetSize(Find.ByIcon(Icons.Clear)));
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, GetIconData(tester).Color);

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: FilterChip.Elevated(
                onDeleted: () => { },
                onSelected: _ => { },
                label: new Text("Elevated FilterChip"))))));

        // Test the elevated chip size with delete button.
        Finds.OneWidget(Find.Text("Elevated FilterChip"));
        Near(new Size(321.9, 48.0), tester.GetSize(Find.ByType<FilterChip>()), 0.001);

        // Test the delete button icon.
        Assert.Equal(new Size(18.0, 18.0), tester.GetSize(Find.ByIcon(Icons.Clear)));
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, GetIconData(tester).Color);
    }

    [Fact(DisplayName = "Material2 - FilterChip supports delete button")]
    public void Material2FilterChipSupportsDeleteButton()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: new FilterChip(
                onDeleted: () => { },
                onSelected: _ => { },
                label: new Text("FilterChip"))))));

        // Test the chip size with delete button.
        Finds.OneWidget(Find.Text("FilterChip"));
        Assert.Equal(new Size(188.0, 48.0), tester.GetSize(Find.ByType<FilterChip>()));

        // Test the delete button icon.
        Assert.Equal(new Size(18.0, 18.0), tester.GetSize(Find.ByIcon(Icons.Cancel)));
        Assert.Equal(theme.IconTheme.Color?.WithAlpha(0xde), GetIconData(tester).Color);

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Material.Material(child: new Center(child: FilterChip.Elevated(
                onDeleted: () => { },
                onSelected: _ => { },
                label: new Text("Elevated FilterChip"))))));

        // Test the elevated chip size with delete button.
        Finds.OneWidget(Find.Text("Elevated FilterChip"));
        Assert.Equal(new Size(314.0, 48.0), tester.GetSize(Find.ByType<FilterChip>()));

        // Test the delete button icon.
        Assert.Equal(new Size(18.0, 18.0), tester.GetSize(Find.ByIcon(Icons.Cancel)));
        Assert.Equal(theme.IconTheme.Color?.WithAlpha(0xde), GetIconData(tester).Color);
    }

    [Fact(DisplayName = "Customize FilterChip delete button")]
    public void CustomizeFilterChipDeleteButton()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildChip(
            Widget? deleteIcon = null,
            Color? deleteIconColor = null,
            string? deleteButtonTooltipMessage = null)
        {
            return new MaterialApp(home: new Material.Material(child: new Center(child: new FilterChip(
                deleteIcon: deleteIcon,
                deleteIconColor: deleteIconColor,
                deleteButtonTooltipMessage: deleteButtonTooltipMessage,
                onDeleted: () => { },
                onSelected: _ => { },
                label: new Text("FilterChip")))));
        }

        // Test the custom delete icon.
        tester.PumpWidget(BuildChip(deleteIcon: new Icon(Icons.Delete)));

        Finds.Nothing(Find.ByIcon(Icons.Clear));
        Finds.OneWidget(Find.ByIcon(Icons.Delete));

        // Test the custom delete icon color.
        tester.PumpWidget(BuildChip(deleteIcon: new Icon(Icons.Delete), deleteIconColor: new Color(0xff00ff00)));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByIcon(Icons.Clear));
        Finds.OneWidget(Find.ByIcon(Icons.Delete));
        Assert.Equal(new Color(0xff00ff00), GetIconData(tester).Color);

        // Test the custom delete button tooltip message.
        tester.PumpWidget(BuildChip(deleteButtonTooltipMessage: "Delete FilterChip"));
        tester.PumpAndSettle();

        // Hover over the delete icon of the chip
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByIcon(Icons.Clear)),
            PointerDeviceKind.Touch);

        tester.PumpAndSettle();

        // Verify the tooltip message is set.
        Finds.OneWidget(Find.WidgetWithText<Tooltip>("Delete FilterChip"));

        gesture.Up();
    }

    [Fact(DisplayName = "FilterChip delete button control test")]
    public void FilterChipDeleteButtonControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var feedback = new FeedbackTester();
        List<string> deletedButtonStrings = [];
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new FilterChip(
            onDeleted: () =>
            {
                deletedButtonStrings.Add("A");
            },
            onSelected: _ => { },
            label: new Text("FilterChip"))))));

        Assert.Equal(0, feedback.ClickSoundCount);

        Assert.Empty(deletedButtonStrings);
        tester.Tap(Find.ByIcon(Icons.Clear));
        Assert.Equal(new List<string> { "A" }, deletedButtonStrings);

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(1, feedback.ClickSoundCount);

        tester.Tap(Find.ByIcon(Icons.Clear));
        Assert.Equal(new List<string> { "A", "A" }, deletedButtonStrings);

        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(2, feedback.ClickSoundCount);

        feedback.Dispose();
    }

    [Fact(DisplayName = "Delete button tooltip is not shown on disabled FilterChip")]
    public void DeleteButtonTooltipIsNotShownOnDisabledFilterChip()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildChip(bool enabled = true)
        {
            return WrapForChip(child: new FilterChip(
                onSelected: enabled ? _ => { } : null,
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

    [Fact(DisplayName = "Material3 - Default FilterChip icon colors")]
    public void Material3DefaultFilterChipIconColors()
    {
        using FrameworkDartTester tester = CreateTester();
        IconData flatAvatar = Icons.Favorite;
        IconData flatDeleteIcon = Icons.Delete;
        IconData elevatedAvatar = Icons.House;
        IconData elevatedDeleteIcon = Icons.ClearAll;
        var theme = new ThemeData();

        Widget BuildChips(bool selected)
        {
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(child: new Column(children: [
                    new FilterChip(
                        avatar: new Icon(flatAvatar),
                        deleteIcon: new Icon(flatDeleteIcon),
                        onSelected: _ => { },
                        label: new Text("FilterChip"),
                        selected: selected,
                        onDeleted: () => { }),
                    FilterChip.Elevated(
                        avatar: new Icon(elevatedAvatar),
                        deleteIcon: new Icon(elevatedDeleteIcon),
                        onSelected: _ => { },
                        label: new Text("Elevated FilterChip"),
                        selected: selected,
                        onDeleted: () => { })
                ])));
        }

        Color GetIconColor(FrameworkDartTester tester, IconData icon)
        {
            return tester.FirstWidget<IconTheme>(Find.Ancestor(
                of: Find.ByIcon(icon),
                matching: Find.ByType<IconTheme>())).Data.Color!;
        }

        // Test unselected state.
        tester.PumpWidget(BuildChips(selected: false));
        // Check the flat chip icon colors.
        Assert.Equal(theme.ColorScheme.Primary, GetIconColor(tester, flatAvatar));
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, GetIconColor(tester, flatDeleteIcon));
        // Check the elevated chip icon colors.
        Assert.Equal(theme.ColorScheme.Primary, GetIconColor(tester, elevatedAvatar));
        Assert.Equal(theme.ColorScheme.OnSurfaceVariant, GetIconColor(tester, elevatedDeleteIcon));

        // Test selected state.
        tester.PumpWidget(BuildChips(selected: true));
        // Check the flat chip icon colors.
        Assert.Equal(theme.ColorScheme.OnSecondaryContainer, GetIconColor(tester, flatAvatar));
        Assert.Equal(theme.ColorScheme.OnSecondaryContainer, GetIconColor(tester, flatDeleteIcon));
        // Check the elevated chip icon colors.
        Assert.Equal(theme.ColorScheme.OnSecondaryContainer, GetIconColor(tester, elevatedAvatar));
        Assert.Equal(theme.ColorScheme.OnSecondaryContainer, GetIconColor(tester, elevatedDeleteIcon));
    }

    [Fact(DisplayName = "FilterChip avatar layout constraints can be customized")]
    public void FilterChipAvatarLayoutConstraintsCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        double border = 1.0;
        double iconSize = 18.0;
        double labelPadding = 8.0;
        double padding = 8.0;
        var labelSize = new Size(100, 100);

        Widget BuildChip(BoxConstraints? avatarBoxConstraints = null)
        {
            return WrapForChip(child: new Center(child: new FilterChip(
                avatarBoxConstraints: avatarBoxConstraints,
                avatar: new Icon(Icons.Favorite),
                label: new Container(width: labelSize.Width, height: labelSize.Width, color: new Color(0xFFFF0000)),
                onSelected: _ => { })));
        }

        // Test default avatar layout constraints.
        tester.PumpWidget(BuildChip());

        Assert.Equal(234.0, tester.GetSize(Find.ByType<FilterChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<FilterChip>()).Height);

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

        Assert.Equal(152.0, tester.GetSize(Find.ByType<FilterChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<FilterChip>()).Height);

        // Calculate the distance between avatar and chip edges.
        chipTopLeft = tester.GetTopLeft(Find.ByWidget(GetMaterial(tester)));
        Assert.Equal(avatarCenter.Dx - (iconSize / 2) - padding - border, chipTopLeft.Dx);
        Assert.Equal(avatarCenter.Dy - (labelSize.Width / 2) - padding - border, chipTopLeft.Dy);

        // Calculate the distance between avatar and label.
        labelTopLeft = tester.GetTopLeft(Find.ByType<Container>());
        Assert.Equal(avatarCenter.Dx + (iconSize / 2) + labelPadding, labelTopLeft.Dx);
    }

    [Fact(DisplayName = "FilterChip delete icon layout constraints can be customized")]
    public void FilterChipDeleteIconLayoutConstraintsCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        double border = 1.0;
        double iconSize = 18.0;
        double labelPadding = 8.0;
        double padding = 8.0;
        var labelSize = new Size(100, 100);

        Widget BuildChip(BoxConstraints? deleteIconBoxConstraints = null)
        {
            return WrapForChip(child: new Center(child: new FilterChip(
                deleteIconBoxConstraints: deleteIconBoxConstraints,
                onDeleted: () => { },
                label: new Container(width: labelSize.Width, height: labelSize.Width, color: new Color(0xFFFF0000)),
                onSelected: _ => { })));
        }

        // Test default delete icon layout constraints.
        tester.PumpWidget(BuildChip());

        Assert.Equal(234.0, tester.GetSize(Find.ByType<FilterChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<FilterChip>()).Height);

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

        Assert.Equal(152.0, tester.GetSize(Find.ByType<FilterChip>()).Width);
        Assert.Equal(118.0, tester.GetSize(Find.ByType<FilterChip>()).Height);

        // Calculate the distance between delete icon and chip edges.
        chipTopRight = tester.GetTopRight(Find.ByWidget(GetMaterial(tester)));
        Assert.Equal(deleteIconCenter.Dx + (iconSize / 2) + padding + border, chipTopRight.Dx);
        Assert.Equal(deleteIconCenter.Dy - (labelSize.Width / 2) - padding - border, chipTopRight.Dy);

        // Calculate the distance between delete icon and label.
        labelTopRight = tester.GetTopRight(Find.ByType<Container>());
        Assert.Equal(deleteIconCenter.Dx - (iconSize / 2) - labelPadding, labelTopRight.Dx);
    }

    [Fact(DisplayName = "FilterChip.chipAnimationStyle is passed to RawChip")]
    public void FilterChipChipAnimationStyleIsPassedToRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipAnimationStyle = new ChipAnimationStyle(
            EnableAnimation: AnimationStyle.NoAnimation,
            SelectAnimation: new AnimationStyle(Duration: Durations.Extralong4));

        tester.PumpWidget(WrapForChip(child: new Center(child: new FilterChip(
            chipAnimationStyle: chipAnimationStyle,
            onSelected: _ => { },
            label: new Text("FilterChip")))));

        Assert.Equal(chipAnimationStyle, tester.Widget<RawChip>(Find.ByType<RawChip>()).ChipAnimationStyle);
    }

    [Fact(DisplayName = "Elevated FilterChip.chipAnimationStyle is passed to RawChip")]
    public void ElevatedFilterChipChipAnimationStyleIsPassedToRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        var chipAnimationStyle = new ChipAnimationStyle(
            EnableAnimation: AnimationStyle.NoAnimation,
            SelectAnimation: new AnimationStyle(Duration: Durations.Extralong4));

        tester.PumpWidget(WrapForChip(child: new Center(child: FilterChip.Elevated(
            chipAnimationStyle: chipAnimationStyle,
            onSelected: _ => { },
            label: new Text("FilterChip")))));

        Assert.Equal(chipAnimationStyle, tester.Widget<RawChip>(Find.ByType<RawChip>()).ChipAnimationStyle);
    }

    [DebugOnlyFact(DisplayName = "FilterChip has expected default mouse cursor on hover")]
    public void FilterChipHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(WrapForChip(child: new Center(child: new FilterChip(
            label: new Text("Chip"),
            onSelected: _ => { }))));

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

    [DebugOnlyFact(DisplayName = "FilterChip mouse cursor behavior")]
    public void FilterChipMouseCursorBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        SystemMouseCursor customCursor = SystemMouseCursors.Grab;

        tester.PumpWidget(WrapForChip(child: new Center(child: new FilterChip(
            mouseCursor: customCursor,
            label: new Text("Chip"),
            onSelected: _ => { }))));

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
            return WrapForChip(child: new Center(child: new FilterChip(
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

    [Fact(DisplayName = "FilterChip does not crash at zero area")]
    public void FilterChipDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: SizedBox.Shrink(
            child: new FilterChip(
            label: new Text("X"),
            onSelected: _ => { }))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<FilterChip>()));
    }

    private static Widget WrapForChip(
        Widget child,
        TextDirection textDirection = TextDirection.Ltr,
        TextScaler? textScaler = null,
        ThemeData? theme = null)
    {
        TextScaler textScalerValue = textScaler ?? TextScaler.NoScaling;
        return new MaterialApp(
            theme: theme,
            home: new Directionality(
                textDirection: textDirection,
                child: new MediaQuery(
                    data: new MediaQueryData(TextScaler: textScalerValue),
                    child: new Material.Material(child: child))));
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

    private static Widget SelectedFilterChip(Color? checkmarkColor = null)
    {
        return new FilterChip(
            label: new Text("InputChip"),
            selected: true,
            showCheckmark: true,
            checkmarkColor: checkmarkColor,
            onSelected: _ => { });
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

    private static RenderBox GetMaterialBox(FrameworkDartTester tester, Finder type)
    {
        return tester.FirstRenderObject<RenderBox>(Find.Descendant(of: type, matching: Find.ByType<CustomPaint>()));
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

    private static Material.Material GetMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<FilterChip>(),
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

    private static Finder FindTooltipContainer(string tooltipText)
    {
        return Find.Ancestor(of: Find.Text(tooltipText), matching: Find.ByType<Container>());
    }
}
