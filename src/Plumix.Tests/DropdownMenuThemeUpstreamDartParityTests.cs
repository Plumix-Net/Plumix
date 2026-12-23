using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/dropdown_menu_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class DropdownMenuThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Finder FindMenuItemButton(string label)
    {
        // For each menu items there are two MenuItemButton widgets.
        // The last one is the real button item in the menu.
        // The first one is not visible, it is part of _DropdownMenuBody
        // which is used to compute the dropdown width.
        return Find.WidgetWithText<MenuItemButton>(label).Last;
    }

    private static Material.Material GetButtonMaterial(FrameworkDartTester tester, string itemLabel)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: FindMenuItemButton(itemLabel),
            matching: Find.ByType<Material.Material>()));
    }

    private static Finder FindMenuPanel()
    {
        return Find.ByWidgetPredicate(w => w is MenuPanel);
    }

    private static Material.Material GetMenuMaterial(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: FindMenuPanel(),
            matching: Find.ByType<Material.Material>()).First);
    }

    [Fact(DisplayName = "DropdownMenuThemeData copyWith, ==, hashCode basics")]
    public void DropdownMenuThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new DropdownMenuThemeData().CopyWith(), new DropdownMenuThemeData());
        Assert.Equal(new DropdownMenuThemeData().CopyWith().GetHashCode(), new DropdownMenuThemeData().GetHashCode());

        var custom = new DropdownMenuThemeData(
            MenuStyle: new MenuStyle(backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Green)),
            InputDecorationTheme: new InputDecorationThemeData(filled: true),
            TextStyle: new TextStyle(FontSize: 25.0));
        DropdownMenuThemeData copy = new DropdownMenuThemeData().CopyWith(
            menuStyle: custom.MenuStyle,
            inputDecorationTheme: custom.InputDecorationTheme,
            textStyle: custom.TextStyle);
        Assert.Equal(custom, copy);
    }

    [Fact(DisplayName = "DropdownMenuThemeData lerp special cases")]
    public void DropdownMenuThemeDataLerpSpecialCases()
    {
        Assert.Equal(new DropdownMenuThemeData(), DropdownMenuThemeData.Lerp(null, null, 0));
        var data = new DropdownMenuThemeData();
        Assert.True(ReferenceEquals(DropdownMenuThemeData.Lerp(data, data, 0.5), data));
    }

    [DebugOnlyFact(DisplayName = "Default DropdownMenuThemeData debugFillProperties")]
    public void DefaultDropdownMenuThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new DropdownMenuThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    [Fact(DisplayName = "With no other configuration, defaults are used")]
    public void WithNoOtherConfigurationDefaultsAreUsed()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new Center(child: new DropdownMenu<int?>(dropdownMenuEntries: [
                new DropdownMenuEntry<int?>(value: 0, label: "Item 0"),
                new DropdownMenuEntry<int?>(value: 1, label: "Item 1"),
                new DropdownMenuEntry<int?>(value: 2, label: "Item 2")
            ])))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(themeData.TextTheme.LabelLarge!.Color, editableText.Style.Color);
        Assert.Equal(themeData.TextTheme.LabelLarge!.Background, editableText.Style.Background);
        Assert.Equal(themeData.TextTheme.LabelLarge!.Shadows, editableText.Style.Shadows);
        Assert.Equal(themeData.TextTheme.LabelLarge!.Decoration, editableText.Style.Decoration);
        Assert.Equal(themeData.TextTheme.LabelLarge!.Locale, editableText.Style.Locale);
        Assert.Equal(themeData.TextTheme.LabelLarge!.WordSpacing, editableText.Style.WordSpacing);

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(new OutlineInputBorder(), textField.Decoration?.Border);

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        tester.Pump();
        Finds.OneWidget(Find.ByType<MenuAnchor>());

        Material.Material material = GetMenuMaterial(tester);
        Assert.Equal(themeData.ColorScheme.SurfaceContainer, material.Color);
        Assert.Equal(themeData.ColorScheme.Shadow, material.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Equal(3.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            material.Shape);

        material = GetButtonMaterial(tester, "Item 0");
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new RoundedRectangleBorder(), material.Shape);
        Assert.Equal(themeData.ColorScheme.OnSurface, material.TextStyle?.Color);
    }

    [Fact(DisplayName = "ThemeData.dropdownMenuTheme overrides defaults")]
    public void ThemeDataDropdownMenuThemeOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(dropdownMenuTheme: new DropdownMenuThemeData(
            TextStyle: new TextStyle(
                Color: MaterialColors.Orange,
                BackgroundColor: MaterialColors.Indigo,
                FontSize: 30.0,
                Shadows: MaterialShadows.ElevationToShadow[1],
                Decoration: TextDecoration.Underline,
                WordSpacing: 2.0),
            MenuStyle: new MenuStyle(
                backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Grey),
                shadowColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Brown),
                surfaceTintColor: new WidgetStatePropertyAll<Color?>(MaterialColors.AmberAccent),
                elevation: new WidgetStatePropertyAll<double?>(10.0),
                shape: new WidgetStatePropertyAll<OutlinedBorder?>(
                    new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(10.0))))),
            InputDecorationTheme: new InputDecorationThemeData(filled: true, fillColor: MaterialColors.LightGreen)));

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new DropdownMenu<int?>(dropdownMenuEntries: [
                new DropdownMenuEntry<int?>(value: 0, label: "Item 0"),
                new DropdownMenuEntry<int?>(value: 1, label: "Item 1"),
                new DropdownMenuEntry<int?>(value: 2, label: "Item 2")
            ])))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(MaterialColors.Orange, editableText.Style.Color);
        Assert.Equal(MaterialColors.Indigo, editableText.Style.BackgroundColor);
        Assert.Equal(MaterialShadows.ElevationToShadow[1], editableText.Style.Shadows);
        Assert.Equal(TextDecoration.Underline, editableText.Style.Decoration);
        Assert.Equal(2.0, editableText.Style.WordSpacing);

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.True(textField.Decoration?.Filled);
        Assert.Equal(MaterialColors.LightGreen, textField.Decoration?.FillColor);

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        tester.Pump();
        Finds.OneWidget(Find.ByType<MenuAnchor>());

        Material.Material material = GetMenuMaterial(tester);
        Assert.Equal(MaterialColors.Grey, material.Color);
        Assert.Equal(MaterialColors.Brown, material.ShadowColor);
        Assert.Equal(MaterialColors.AmberAccent, material.SurfaceTintColor);
        Assert.Equal(10.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(10.0))),
            material.Shape);

        material = GetButtonMaterial(tester, "Item 0");
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new RoundedRectangleBorder(), material.Shape);
        Assert.Equal(theme.ColorScheme.OnSurface, material.TextStyle?.Color);
    }

    [Fact(DisplayName = "DropdownMenuTheme overrides ThemeData and defaults")]
    public void DropdownMenuThemeOverridesThemeDataAndDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var global = new DropdownMenuThemeData(
            TextStyle: new TextStyle(
                Color: MaterialColors.Orange,
                BackgroundColor: MaterialColors.Indigo,
                FontSize: 30.0,
                Shadows: MaterialShadows.ElevationToShadow[1],
                Decoration: TextDecoration.Underline,
                WordSpacing: 2.0),
            MenuStyle: new MenuStyle(
                backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Grey),
                shadowColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Brown),
                surfaceTintColor: new WidgetStatePropertyAll<Color?>(MaterialColors.AmberAccent),
                elevation: new WidgetStatePropertyAll<double?>(10.0),
                shape: new WidgetStatePropertyAll<OutlinedBorder?>(
                    new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(10.0))))),
            InputDecorationTheme: new InputDecorationThemeData(filled: true, fillColor: MaterialColors.LightGreen));

        var dropdownMenuTheme = new DropdownMenuThemeData(
            TextStyle: new TextStyle(
                Color: MaterialColors.Red,
                BackgroundColor: MaterialColors.Orange,
                FontSize: 27.0,
                Shadows: MaterialShadows.ElevationToShadow[2],
                Decoration: TextDecoration.LineThrough,
                WordSpacing: 5.0),
            MenuStyle: new MenuStyle(
                backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Yellow),
                shadowColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Green),
                surfaceTintColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Teal),
                elevation: new WidgetStatePropertyAll<double?>(15.0),
                shape: new WidgetStatePropertyAll<OutlinedBorder?>(
                    new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(8.0))))),
            InputDecorationTheme: new InputDecorationThemeData(filled: true, fillColor: MaterialColors.Blue));

        var theme = new ThemeData(dropdownMenuTheme: global);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new DropdownMenuTheme(
                data: dropdownMenuTheme,
                child: new Scaffold(body: new Center(child: new DropdownMenu<int?>(dropdownMenuEntries: [
                    new DropdownMenuEntry<int?>(value: 0, label: "Item 0"),
                    new DropdownMenuEntry<int?>(value: 1, label: "Item 1"),
                    new DropdownMenuEntry<int?>(value: 2, label: "Item 2")
                ]))))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(MaterialColors.Red, editableText.Style.Color);
        Assert.Equal(MaterialColors.Orange, editableText.Style.BackgroundColor);
        Assert.Equal(27.0, editableText.Style.FontSize);
        Assert.Equal(MaterialShadows.ElevationToShadow[2], editableText.Style.Shadows);
        Assert.Equal(TextDecoration.LineThrough, editableText.Style.Decoration);
        Assert.Equal(5.0, editableText.Style.WordSpacing);

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.True(textField.Decoration?.Filled);
        Assert.Equal(MaterialColors.Blue, textField.Decoration?.FillColor);

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        tester.Pump();
        Finds.OneWidget(Find.ByType<MenuAnchor>());

        Material.Material material = GetMenuMaterial(tester);
        Assert.Equal(MaterialColors.Yellow, material.Color);
        Assert.Equal(MaterialColors.Green, material.ShadowColor);
        Assert.Equal(MaterialColors.Teal, material.SurfaceTintColor);
        Assert.Equal(15.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(8.0))),
            material.Shape);

        material = GetButtonMaterial(tester, "Item 0");
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new RoundedRectangleBorder(), material.Shape);
        Assert.Equal(theme.ColorScheme.OnSurface, material.TextStyle?.Color);
    }

    [Fact(DisplayName = "Widget parameters overrides DropdownMenuTheme, ThemeData and defaults")]
    public void WidgetParametersOverridesDropdownMenuThemeThemeDataAndDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var global = new DropdownMenuThemeData(
            TextStyle: new TextStyle(
                Color: MaterialColors.Orange,
                BackgroundColor: MaterialColors.Indigo,
                FontSize: 30.0,
                Shadows: MaterialShadows.ElevationToShadow[1],
                Decoration: TextDecoration.Underline,
                WordSpacing: 2.0),
            MenuStyle: new MenuStyle(
                backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Grey),
                shadowColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Brown),
                surfaceTintColor: new WidgetStatePropertyAll<Color?>(MaterialColors.AmberAccent),
                elevation: new WidgetStatePropertyAll<double?>(10.0),
                shape: new WidgetStatePropertyAll<OutlinedBorder?>(
                    new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(10.0))))),
            InputDecorationTheme: new InputDecorationThemeData(filled: true, fillColor: MaterialColors.LightGreen));

        var dropdownMenuTheme = new DropdownMenuThemeData(
            TextStyle: new TextStyle(
                Color: MaterialColors.Red,
                BackgroundColor: MaterialColors.Orange,
                FontSize: 27.0,
                Shadows: MaterialShadows.ElevationToShadow[2],
                Decoration: TextDecoration.LineThrough,
                WordSpacing: 5.0),
            MenuStyle: new MenuStyle(
                backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Yellow),
                shadowColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Green),
                surfaceTintColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Teal),
                elevation: new WidgetStatePropertyAll<double?>(15.0),
                shape: new WidgetStatePropertyAll<OutlinedBorder?>(
                    new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(8.0))))),
            InputDecorationTheme: new InputDecorationThemeData(filled: true, fillColor: MaterialColors.Blue));

        var theme = new ThemeData(dropdownMenuTheme: global);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new DropdownMenuTheme(
                data: dropdownMenuTheme,
                child: new Scaffold(body: new Center(child: new DropdownMenu<int?>(
                    textStyle: new TextStyle(
                        Color: MaterialColors.Pink,
                        BackgroundColor: MaterialColors.Cyan,
                        FontSize: 32.0,
                        Shadows: MaterialShadows.ElevationToShadow[3],
                        Decoration: TextDecoration.Overline,
                        WordSpacing: 3.0),
                    menuStyle: new MenuStyle(
                        backgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.LimeAccent),
                        shadowColor: new WidgetStatePropertyAll<Color?>(MaterialColors.DeepOrangeAccent),
                        surfaceTintColor: new WidgetStatePropertyAll<Color?>(MaterialColors.LightBlue),
                        elevation: new WidgetStatePropertyAll<double?>(21.0),
                        shape: new WidgetStatePropertyAll<OutlinedBorder?>(
                            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(15.0))))),
                    inputDecorationTheme: new InputDecorationThemeData(
                        filled: true,
                        fillColor: MaterialColors.DeepPurple),
                    dropdownMenuEntries: [
                        new DropdownMenuEntry<int?>(value: 0, label: "Item 0"),
                        new DropdownMenuEntry<int?>(value: 1, label: "Item 1"),
                        new DropdownMenuEntry<int?>(value: 2, label: "Item 2")
                    ]))))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(MaterialColors.Pink, editableText.Style.Color);
        Assert.Equal(MaterialColors.Cyan, editableText.Style.BackgroundColor);
        Assert.Equal(32.0, editableText.Style.FontSize);
        Assert.Equal(MaterialShadows.ElevationToShadow[3], editableText.Style.Shadows);
        Assert.Equal(TextDecoration.Overline, editableText.Style.Decoration);
        Assert.Equal(3.0, editableText.Style.WordSpacing);

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.True(textField.Decoration?.Filled);
        Assert.Equal(MaterialColors.DeepPurple, textField.Decoration?.FillColor);

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        tester.Pump();
        Finds.OneWidget(Find.ByType<MenuAnchor>());

        Material.Material material = GetMenuMaterial(tester);
        Assert.Equal(MaterialColors.LimeAccent, material.Color);
        Assert.Equal(MaterialColors.DeepOrangeAccent, material.ShadowColor);
        Assert.Equal(MaterialColors.LightBlue, material.SurfaceTintColor);
        Assert.Equal(21.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(15.0))),
            material.Shape);

        material = GetButtonMaterial(tester, "Item 0");
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new RoundedRectangleBorder(), material.Shape);
        Assert.Equal(theme.ColorScheme.OnSurface, material.TextStyle?.Color);
    }

    [Fact(DisplayName = "DropdownMenuThemeData.menuStyle.disabledColor is being applied when the menu is disabled")]
    public void DropdownMenuThemeDataMenuStyleDisabledColorIsBeingAppliedWhenTheMenuIsDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dropdownMenuTheme: new DropdownMenuThemeData(DisabledColor: MaterialColors.Grey)),
            home: new Scaffold(body: new Center(child: new DropdownMenu<int?>(
                enabled: false,
                initialSelection: 0,
                dropdownMenuEntries: [
                    new DropdownMenuEntry<int?>(value: 0, label: "Item 0"),
                    new DropdownMenuEntry<int?>(value: 1, label: "Item 1"),
                    new DropdownMenuEntry<int?>(value: 2, label: "Item 2")
                ])))));

        // make sure the displaying text has grey color
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(MaterialColors.Grey, editableText.Style.Color);
    }
}
