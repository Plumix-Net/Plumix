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

// Dart parity source: material_ui/test/dropdown_menu_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class DropdownMenuUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly string LongText = "one two three four five six seven eight nine ten eleven twelve";

    private static readonly List<DropdownMenuEntry<TestMenu>> MenuChildren =
    [
        .. TestMenu.Values.Select(value => new DropdownMenuEntry<TestMenu>(value: value, label: value.Label)),
    ];

    private static readonly List<DropdownMenuEntry<TestMenu>> MenuChildrenWithIcons =
    [
        .. TestMenu.Values.Select(value => new DropdownMenuEntry<TestMenu>(
            value: value,
            label: value.Label,
            leadingIcon: new Icon(key: LeadingIconKey(value), icon: Icons.Alarm),
            trailingIcon: new Icon(key: TrailingIconKey(value), icon: Icons.Abc))),
    ];

    private static readonly double LeadingIconToInputPadding = 4.0;

    private static ValueKey<string> LeadingIconKey(TestMenu menuEntry) =>
        new ValueKey<string>($"leading-{menuEntry.Label}");

    private static ValueKey<string> TrailingIconKey(TestMenu menuEntry) =>
        new ValueKey<string>($"trailing-{menuEntry.Label}");

    private static Widget BuildTest<T>(
        ThemeData themeData,
        List<DropdownMenuEntry<T>> entries,
        double? width = null,
        double? menuHeight = null,
        Widget? leadingIcon = null,
        Widget? label = null,
        InputDecorationThemeData? decorationTheme = null)
    {
        return new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<T>(
                label: label,
                leadingIcon: leadingIcon,
                width: width,
                menuHeight: menuHeight,
                dropdownMenuEntries: entries,
                inputDecorationTheme: decorationTheme)));
    }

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

    private static bool IsItemHighlighted(FrameworkDartTester tester, ThemeData themeData, string itemLabel)
    {
        Color? color = GetButtonMaterial(tester, itemLabel).Color;
        return Equals(color, themeData.ColorScheme.OnSurface.WithOpacity(0.12));
    }

    private static Finder FindMenuPanel()
    {
        return Find.ByWidgetPredicate(w => w is MenuPanel);
    }

    private static Finder FindMenuMaterial()
    {
        return Find.Descendant(of: FindMenuPanel(), matching: Find.ByType<Material.Material>()).First;
    }

    [Fact(DisplayName = "DropdownMenu defaults")]
    public void DropdownMenuDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(BuildTest(themeData, MenuChildren));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(themeData.TextTheme.BodyLarge!.Color, editableText.Style.Color);
        Assert.Equal(themeData.TextTheme.BodyLarge!.Background, editableText.Style.Background);
        Assert.Equal(themeData.TextTheme.BodyLarge!.Shadows, editableText.Style.Shadows);
        Assert.Equal(themeData.TextTheme.BodyLarge!.Decoration, editableText.Style.Decoration);
        Assert.Equal(themeData.TextTheme.BodyLarge!.Locale, editableText.Style.Locale);
        Assert.Equal(themeData.TextTheme.BodyLarge!.WordSpacing, editableText.Style.WordSpacing);
        Assert.Equal(16.0, editableText.Style.FontSize);
        Assert.Equal(1.5, editableText.Style.Height);

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(new OutlineInputBorder(), textField.Decoration?.Border);
        Assert.Equal(16.0, textField.Style?.FontSize);
        Assert.Equal(1.5, textField.Style?.Height);

        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        tester.Pump();
        Finds.OneWidget(Find.ByType<MenuAnchor>());

        Material.Material material = tester.Widget<Material.Material>(FindMenuMaterial());
        Assert.Equal(themeData.ColorScheme.SurfaceContainer, material.Color);
        Assert.Equal(themeData.ColorScheme.Shadow, material.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Equal(3.0, material.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            material.Shape);

        material = GetButtonMaterial(tester, TestMenu.MainMenu0.Label);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new RoundedRectangleBorder(), material.Shape);
        Assert.Equal(themeData.ColorScheme.OnSurface, material.TextStyle?.Color);
        Assert.Equal(14.0, material.TextStyle?.FontSize);
        Assert.Equal(1.43, material.TextStyle?.Height);
    }

    private static readonly Color FocusedBackgroundColor = new Color(0xffff0000);

    private static readonly Color FocusedForegroundColor = new Color(0xff00ff00);

    private static readonly Color FocusedIconColor = new Color(0xff0000ff);

    private static readonly Color FocusedOverlayColor = new Color(0xffff00ff);

    private static readonly Color DefaultBackgroundColor = new Color(0xff00ffff);

    private static readonly Color DefaultForegroundColor = new Color(0xff000000);

    private static readonly Color DefaultIconColor = new Color(0xffffffff);

    private static readonly Color DefaultOverlayColor = new Color(0xffffff00);

    private static readonly ButtonStyle CustomButtonStyle = new ButtonStyle(
        BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Focused))
            {
                return FocusedBackgroundColor;
            }
            return DefaultBackgroundColor;
        }),
        ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Focused))
            {
                return FocusedForegroundColor;
            }
            return DefaultForegroundColor;
        }),
        IconColor: WidgetStateProperty<Color?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Focused))
            {
                return FocusedIconColor;
            }
            return DefaultIconColor;
        }),
        OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Focused))
            {
                return FocusedOverlayColor;
            }
            return DefaultOverlayColor;
        }));

    private static readonly List<DropdownMenuEntry<TestMenu>> StyledMenuEntries =
    [
        .. MenuChildrenWithIcons.Select(entryWithIcons => new DropdownMenuEntry<TestMenu>(
            value: entryWithIcons.Value,
            label: entryWithIcons.Label,
            leadingIcon: entryWithIcons.LeadingIcon,
            trailingIcon: entryWithIcons.TrailingIcon,
            style: CustomButtonStyle)),
    ];

    private static TextStyle? IconStyle(FrameworkDartTester tester, Key key)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByKey(key),
            matching: Find.ByType<RichText>()).Last);
        return iconRichText.Text.Style;
    }

    private static RenderObject OverlayPainter(FrameworkDartTester tester, TestMenu menuItem)
    {
        return tester.RenderObject<RenderObject>(Find.Descendant(
            of: FindMenuItemButton(menuItem.Label),
            matching: Find.ByElementPredicate(element => element.RenderObject is RenderInkFeatures)).Last);
    }

    [Fact(DisplayName = "defaults are correct")]
    public void DefaultsAreCorrect()
    {
        using FrameworkDartTester tester = CreateTester();
        TestMenu selectedItem = TestMenu.MainMenu3;
        TestMenu nonSelectedItem = TestMenu.MainMenu2;

        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                initialSelection: selectedItem,
                dropdownMenuEntries: MenuChildrenWithIcons))));

        // Open the menu.
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        Material.Material selectedButtonMaterial = GetButtonMaterial(tester, selectedItem.Label);
        Assert.Equal(themeData.ColorScheme.OnSurface.WithOpacity(0.12), selectedButtonMaterial.Color);
        Assert.Equal(themeData.ColorScheme.OnSurface, selectedButtonMaterial.TextStyle?.Color);
        Assert.Equal(themeData.ColorScheme.OnSurfaceVariant, IconStyle(tester, LeadingIconKey(selectedItem))?.Color);

        Material.Material nonSelectedButtonMaterial = GetButtonMaterial(tester, nonSelectedItem.Label);
        Assert.Equal(MaterialColors.Transparent, nonSelectedButtonMaterial.Color);
        Assert.Equal(themeData.ColorScheme.OnSurface, nonSelectedButtonMaterial.TextStyle?.Color);
        Assert.Equal(
            themeData.ColorScheme.OnSurfaceVariant,
            IconStyle(tester, LeadingIconKey(nonSelectedItem))?.Color);

        // Hover the selected item.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(FindMenuItemButton(selectedItem.Label)));
        tester.Pump();

        PaintAssert.Paints(
            OverlayPainter(tester, selectedItem),
            PaintPattern.Paints
                .Rect(color: themeData.ColorScheme.OnSurface.WithOpacity(0.1).WithAlpha(0)));

        // Hover a non-selected item.
        gesture.MoveTo(tester.GetCenter(FindMenuItemButton(nonSelectedItem.Label)));
        tester.Pump();

        PaintAssert.Paints(
            OverlayPainter(tester, nonSelectedItem),
            PaintPattern.Paints
                .Rect(color: themeData.ColorScheme.OnSurface.WithOpacity(0.08).WithAlpha(0)));

        gesture.RemovePointer();
    }

    [Fact(DisplayName = "can be overridden at application theme level")]
    public void CanBeOverriddenAtApplicationThemeLevel()
    {
        using FrameworkDartTester tester = CreateTester();
        TestMenu selectedItem = TestMenu.MainMenu3;
        TestMenu nonSelectedItem = TestMenu.MainMenu2;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(menuButtonTheme: new MenuButtonThemeData(style: CustomButtonStyle)),
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                initialSelection: selectedItem,
                dropdownMenuEntries: MenuChildrenWithIcons))));

        // Open the menu.
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        Material.Material selectedButtonMaterial = GetButtonMaterial(tester, selectedItem.Label);
        Assert.Equal(FocusedBackgroundColor, selectedButtonMaterial.Color);
        Assert.Equal(FocusedForegroundColor, selectedButtonMaterial.TextStyle?.Color);
        Assert.Equal(FocusedIconColor, IconStyle(tester, LeadingIconKey(selectedItem))?.Color);

        Material.Material nonSelectedButtonMaterial = GetButtonMaterial(tester, nonSelectedItem.Label);
        Assert.Equal(DefaultBackgroundColor, nonSelectedButtonMaterial.Color);
        Assert.Equal(DefaultForegroundColor, nonSelectedButtonMaterial.TextStyle?.Color);
        Assert.Equal(DefaultIconColor, IconStyle(tester, LeadingIconKey(nonSelectedItem))?.Color);

        // Hover the selected item.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(FindMenuItemButton(selectedItem.Label)));
        tester.Pump();

        PaintAssert.Paints(
            OverlayPainter(tester, selectedItem),
            PaintPattern.Paints
                .Rect(color: FocusedOverlayColor.WithAlpha(0)));

        // Hover a non-selected item.
        gesture.MoveTo(tester.GetCenter(FindMenuItemButton(nonSelectedItem.Label)));
        tester.Pump();

        PaintAssert.Paints(
            OverlayPainter(tester, nonSelectedItem),
            PaintPattern.Paints
                .Rect(color: DefaultOverlayColor.WithAlpha(0)));

        gesture.RemovePointer();
    }

    [Fact(DisplayName = "can be overridden at menu entry level")]
    public void CanBeOverriddenAtMenuEntryLevel()
    {
        using FrameworkDartTester tester = CreateTester();
        TestMenu selectedItem = TestMenu.MainMenu3;
        TestMenu nonSelectedItem = TestMenu.MainMenu2;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            initialSelection: selectedItem,
            dropdownMenuEntries: StyledMenuEntries))));

        // Open the menu.
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        Material.Material selectedButtonMaterial = GetButtonMaterial(tester, selectedItem.Label);
        Assert.Equal(FocusedBackgroundColor, selectedButtonMaterial.Color);
        Assert.Equal(FocusedForegroundColor, selectedButtonMaterial.TextStyle?.Color);
        Assert.Equal(FocusedIconColor, IconStyle(tester, LeadingIconKey(selectedItem))?.Color);

        Material.Material nonSelectedButtonMaterial = GetButtonMaterial(tester, nonSelectedItem.Label);
        Assert.Equal(DefaultBackgroundColor, nonSelectedButtonMaterial.Color);
        Assert.Equal(DefaultForegroundColor, nonSelectedButtonMaterial.TextStyle?.Color);
        Assert.Equal(DefaultIconColor, IconStyle(tester, LeadingIconKey(nonSelectedItem))?.Color);

        // Hover the selected item.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(FindMenuItemButton(selectedItem.Label)));
        tester.Pump();

        PaintAssert.Paints(
            OverlayPainter(tester, selectedItem),
            PaintPattern.Paints
                .Rect(color: FocusedOverlayColor.WithAlpha(0)));

        // Hover a non-selected item.
        gesture.MoveTo(tester.GetCenter(FindMenuItemButton(nonSelectedItem.Label)));
        tester.Pump();

        PaintAssert.Paints(
            OverlayPainter(tester, nonSelectedItem),
            PaintPattern.Paints
                .Rect(color: DefaultOverlayColor.WithAlpha(0)));

        gesture.RemovePointer();
    }

    [Fact(DisplayName = "defined at menu entry level takes precedence")]
    public void DefinedAtMenuEntryLevelTakesPrecedence()
    {
        using FrameworkDartTester tester = CreateTester();
        TestMenu selectedItem = TestMenu.MainMenu3;
        TestMenu nonSelectedItem = TestMenu.MainMenu2;

        var luckyColor = new Color(0xff777777);
        var singleColorButtonStyle = new ButtonStyle(
            BackgroundColor: WidgetStateProperty<Color?>.All(luckyColor),
            ForegroundColor: WidgetStateProperty<Color?>.All(luckyColor),
            IconColor: WidgetStateProperty<Color?>.All(luckyColor),
            OverlayColor: WidgetStateProperty<Color?>.All(luckyColor));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(menuButtonTheme: new MenuButtonThemeData(style: singleColorButtonStyle)),
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                initialSelection: selectedItem,
                dropdownMenuEntries: StyledMenuEntries))));

        // Open the menu.
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        Material.Material selectedButtonMaterial = GetButtonMaterial(tester, selectedItem.Label);
        Assert.Equal(FocusedBackgroundColor, selectedButtonMaterial.Color);
        Assert.Equal(FocusedForegroundColor, selectedButtonMaterial.TextStyle?.Color);
        Assert.Equal(FocusedIconColor, IconStyle(tester, LeadingIconKey(selectedItem))?.Color);

        Material.Material nonSelectedButtonMaterial = GetButtonMaterial(tester, nonSelectedItem.Label);
        Assert.Equal(DefaultBackgroundColor, nonSelectedButtonMaterial.Color);
        Assert.Equal(DefaultForegroundColor, nonSelectedButtonMaterial.TextStyle?.Color);
        Assert.Equal(DefaultIconColor, IconStyle(tester, LeadingIconKey(nonSelectedItem))?.Color);

        // Hover the selected item.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(FindMenuItemButton(selectedItem.Label)));
        tester.Pump();

        PaintAssert.Paints(
            OverlayPainter(tester, selectedItem),
            PaintPattern.Paints
                .Rect(color: FocusedOverlayColor.WithAlpha(0)));

        // Hover a non-selected item.
        gesture.MoveTo(tester.GetCenter(FindMenuItemButton(nonSelectedItem.Label)));
        tester.Pump();

        PaintAssert.Paints(
            OverlayPainter(tester, nonSelectedItem),
            PaintPattern.Paints
                .Rect(color: DefaultOverlayColor.WithAlpha(0)));

        gesture.RemovePointer();
    }

    [Fact(DisplayName = "defined at menu entry level and application level are merged")]
    public void DefinedAtMenuEntryLevelAndApplicationLevelAreMerged()
    {
        using FrameworkDartTester tester = CreateTester();
        TestMenu selectedItem = TestMenu.MainMenu3;
        TestMenu nonSelectedItem = TestMenu.MainMenu2;

        var luckyColor = new Color(0xff777777);
        var partialButtonStyle = new ButtonStyle(
            BackgroundColor: WidgetStateProperty<Color?>.All(luckyColor),
            ForegroundColor: WidgetStateProperty<Color?>.All(luckyColor));

        List<DropdownMenuEntry<TestMenu>> partiallyStyledMenuEntries = [];
        foreach (var entryWithIcons in MenuChildrenWithIcons)
        {
            partiallyStyledMenuEntries.Add(new DropdownMenuEntry<TestMenu>(
                value: entryWithIcons.Value,
                label: entryWithIcons.Label,
                leadingIcon: entryWithIcons.LeadingIcon,
                trailingIcon: entryWithIcons.TrailingIcon,
                style: partialButtonStyle));
        }

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(menuButtonTheme: new MenuButtonThemeData(style: CustomButtonStyle)),
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                initialSelection: selectedItem,
                dropdownMenuEntries: partiallyStyledMenuEntries))));

        // Open the menu.
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        Material.Material selectedButtonMaterial = GetButtonMaterial(tester, selectedItem.Label);
        Assert.Equal(luckyColor, selectedButtonMaterial.Color);
        Assert.Equal(luckyColor, selectedButtonMaterial.TextStyle?.Color);
        Assert.Equal(FocusedIconColor, IconStyle(tester, LeadingIconKey(selectedItem))?.Color);

        Material.Material nonSelectedButtonMaterial = GetButtonMaterial(tester, nonSelectedItem.Label);
        Assert.Equal(luckyColor, nonSelectedButtonMaterial.Color);
        Assert.Equal(luckyColor, nonSelectedButtonMaterial.TextStyle?.Color);
        Assert.Equal(DefaultIconColor, IconStyle(tester, LeadingIconKey(nonSelectedItem))?.Color);

        // Hover the selected item.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(FindMenuItemButton(selectedItem.Label)));
        tester.Pump();

        PaintAssert.Paints(
            OverlayPainter(tester, selectedItem),
            PaintPattern.Paints
                .Rect(color: FocusedOverlayColor.WithAlpha(0)));

        // Hover a non-selected item.
        gesture.MoveTo(tester.GetCenter(FindMenuItemButton(nonSelectedItem.Label)));
        tester.Pump();

        PaintAssert.Paints(
            OverlayPainter(tester, nonSelectedItem),
            PaintPattern.Paints
                .Rect(color: DefaultOverlayColor.WithAlpha(0)));

        gesture.RemovePointer();
    }

    // Regression test for https://github.com/flutter/flutter/issues/177363.
    [Fact(DisplayName = "textStyle property is resolved when item is highlighted")]
    public void TextStylePropertyIsResolvedWhenItemIsHighlighted()
    {
        using FrameworkDartTester tester = CreateTester();
        TestMenu selectedItem = TestMenu.MainMenu3;
        TestMenu nonSelectedItem = TestMenu.MainMenu2;

        var customButtonStyle =
            new ButtonStyle(TextStyle: WidgetStateProperty<TextStyle?>.ResolveWith(states =>
                new TextStyle(FontWeight: states.Contains(WidgetState.Focused)
            ? FontWeight.Bold
            : FontWeight.Normal)));

        List<DropdownMenuEntry<TestMenu>> menuEntries = [];
        foreach (var item in MenuChildren)
        {
            menuEntries.Add(new DropdownMenuEntry<TestMenu>(
                value: item.Value,
                label: item.Label,
                style: customButtonStyle));
        }

        TextStyle? GetItemLabelStyle(string label)
        {
            RenderObject paragraph = tester.Element(Find.Descendant(
                of: FindMenuItemButton(label),
                matching: Find.Text(label))).RenderObject!;
            return (((RenderParagraph)paragraph)).Text.Style;
        }

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            initialSelection: selectedItem,
            dropdownMenuEntries: menuEntries))));

        // Open the menu.
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        Assert.Equal(FontWeight.Bold, GetItemLabelStyle(selectedItem.Label)?.FontWeight);
        Assert.Equal(FontWeight.Normal, GetItemLabelStyle(nonSelectedItem.Label)?.FontWeight);
    }

    [Fact(DisplayName = "Inner TextField is disabled when DropdownMenu is disabled")]
    public void InnerTextFieldIsDisabledWhenDropdownMenuIsDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SafeArea(child: new DropdownMenu<TestMenu>(
            enabled: false,
            dropdownMenuEntries: MenuChildren)))));

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.False(textField.Enabled);
        Finder menuMaterial = Find.Ancestor(
            of: Find.ByType<SingleChildScrollView>(),
            matching: Find.ByType<Material.Material>());
        Finds.Nothing(menuMaterial);

        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        Finder updatedMenuMaterial = Find.Ancestor(
            of: Find.ByType<SingleChildScrollView>(),
            matching: Find.ByType<Material.Material>());
        Finds.Nothing(updatedMenuMaterial);
    }

    [Fact(DisplayName = "Inner IconButton is disabled when DropdownMenu is disabled")]
    public void InnerIconButtonIsDisabledWhenDropdownMenuIsDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/149598.
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SafeArea(child: new DropdownMenu<TestMenu>(
            enabled: false,
            dropdownMenuEntries: MenuChildren)))));

        IconButton trailingButton = tester.Widget<IconButton>(
            Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        Assert.Null(trailingButton.OnPressed);
    }

    [Fact(DisplayName = "Material2 - The width of the text field should always be the same as the menu view")]
    public void Material2TheWidthOfTheTextFieldShouldAlwaysBeTheSameAsTheMenuView()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(useMaterial3: false);
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new SafeArea(child: new DropdownMenu<TestMenu>(dropdownMenuEntries: MenuChildren)))));

        Finder textField = Find.ByType<TextField>();
        Size anchorSize = tester.GetSize(textField);
        Assert.Equal(new Size(180.0, 56.0), anchorSize);

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();

        Finder menuMaterial = Find.Ancestor(
            of: Find.ByType<SingleChildScrollView>(),
            matching: Find.ByType<Material.Material>()).First;
        Size menuSize = tester.GetSize(menuMaterial);
        Assert.Equal(new Size(180.0, 304.0), menuSize);

        // The text field should have same width as the menu
        // when the width property is not null.
        tester.PumpWidget(BuildTest(themeData, MenuChildren, width: 200.0));

        Finder anchor = Find.ByType<TextField>();
        double width = tester.GetSize(anchor).Width;
        Assert.Equal(200.0, width);

        tester.Tap(anchor);
        tester.PumpAndSettle();

        Finder updatedMenu = Find.Ancestor(
            of: Find.ByType<SingleChildScrollView>(),
            matching: Find.ByType<Material.Material>()).First;
        double updatedMenuWidth = tester.GetSize(updatedMenu).Width;
        Assert.Equal(200.0, updatedMenuWidth);
    }

    [Fact(DisplayName = "Material3 - The width of the text field should always be the same as the menu view")]
    public void Material3TheWidthOfTheTextFieldShouldAlwaysBeTheSameAsTheMenuView()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(
                body: new SafeArea(child: new DropdownMenu<TestMenu>(dropdownMenuEntries: MenuChildren)))));

        Finder textField = Find.ByType<TextField>();
        double anchorWidth = tester.GetSize(textField).Width;
        Near(184.5, anchorWidth, 0.1);

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();

        Finder menuMaterial = Find.Ancestor(
            of: Find.ByType<SingleChildScrollView>(),
            matching: Find.ByType<Material.Material>()).First;
        double menuWidth = tester.GetSize(menuMaterial).Width;
        Near(184.5, menuWidth, 0.1);

        // The text field should have same width as the menu
        // when the width property is not null.
        tester.PumpWidget(BuildTest(themeData, MenuChildren, width: 200.0));

        Finder anchor = Find.ByType<TextField>();
        double width = tester.GetSize(anchor).Width;
        Assert.Equal(200.0, width);

        tester.Tap(anchor);
        tester.PumpAndSettle();

        Finder updatedMenu = Find.Ancestor(
            of: Find.ByType<SingleChildScrollView>(),
            matching: Find.ByType<Material.Material>()).First;
        double updatedMenuWidth = tester.GetSize(updatedMenu).Width;
        Assert.Equal(200.0, updatedMenuWidth);
    }

    [Fact(DisplayName = "The width property can customize the width of the dropdown menu")]
    public void TheWidthPropertyCanCustomizeTheWidthOfTheDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        List<DropdownMenuEntry<ShortMenu>> shortMenuItems = [];

        foreach (ShortMenu value in ShortMenu.Values)
        {
            var entry = new DropdownMenuEntry<ShortMenu>(value: value, label: value.Label);
            shortMenuItems.Add(entry);
        }

        double customBigWidth = 250.0;
        tester.PumpWidget(BuildTest(themeData, shortMenuItems, width: customBigWidth));
        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<DropdownMenu<ShortMenu>>());
        Assert.Equal(customBigWidth, box.Size.Width);

        tester.Tap(Find.ByType<DropdownMenu<ShortMenu>>());
        tester.Pump();
        Finds.NWidgets(Find.ByType<MenuItemButton>(), 6);
        Size buttonSize = tester.GetSize(FindMenuItemButton("I0"));
        Assert.Equal(customBigWidth, buttonSize.Width);

        // reset test
        tester.PumpWidget(new Container());
        double customSmallWidth = 100.0;
        tester.PumpWidget(BuildTest(themeData, shortMenuItems, width: customSmallWidth));
        box = tester.FirstRenderObject<RenderBox>(Find.ByType<DropdownMenu<ShortMenu>>());
        Assert.Equal(customSmallWidth, box.Size.Width);

        tester.Tap(Find.ByType<DropdownMenu<ShortMenu>>());
        tester.Pump();
        Finds.NWidgets(Find.ByType<MenuItemButton>(), 6);
        buttonSize = tester.GetSize(FindMenuItemButton("I0"));
        Assert.Equal(customSmallWidth, buttonSize.Width);
    }

    [Fact(DisplayName = "The width property update test")]
    public void TheWidthPropertyUpdateTest()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/120567
        var themeData = new ThemeData();
        List<DropdownMenuEntry<ShortMenu>> shortMenuItems = [];

        foreach (ShortMenu value in ShortMenu.Values)
        {
            var entry = new DropdownMenuEntry<ShortMenu>(value: value, label: value.Label);
            shortMenuItems.Add(entry);
        }

        double customWidth = 250.0;
        tester.PumpWidget(BuildTest(themeData, shortMenuItems, width: customWidth));
        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<DropdownMenu<ShortMenu>>());
        Assert.Equal(customWidth, box.Size.Width);

        // Update width
        customWidth = 400.0;
        tester.PumpWidget(BuildTest(themeData, shortMenuItems, width: customWidth));
        box = tester.FirstRenderObject<RenderBox>(Find.ByType<DropdownMenu<ShortMenu>>());
        Assert.Equal(customWidth, box.Size.Width);
    }

    [Fact(DisplayName = "The width is determined by the menu entries")]
    public void TheWidthIsDeterminedByTheMenuEntries()
    {
        using FrameworkDartTester tester = CreateTester();
        double entryLabelWidth = 100;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<int?>(dropdownMenuEntries: [
            new DropdownMenuEntry<int?>(value: 0, label: "Flutter", labelWidget: new SizedBox(width: entryLabelWidth))
        ]))));

        double width = tester.GetSize(Find.ByType<DropdownMenu<int?>>()).Width;
        double menuEntryPadding = 24.0; // See _kDefaultHorizontalPadding.
        double decorationStartGap = 4.0; // See _kInputStartGap.
        double leadingWidth = 16.0;
        double trailingWidth = 56.0;

        Assert.Equal(entryLabelWidth + leadingWidth + trailingWidth + menuEntryPadding + decorationStartGap, width);
    }

    // Regression test for https://github.com/flutter/flutter/issues/151769
    [Fact(DisplayName = "expandedInsets can use EdgeInsets or EdgeInsetsDirectional")]
    public void ExpandedInsetsCanUseEdgeInsetsOrEdgeInsetsDirectional()
    {
        using FrameworkDartTester tester = CreateTester();
        double parentWidth = 500.0;
        List<DropdownMenuEntry<ShortMenu>> shortMenuItems = [];
        foreach (ShortMenu value in ShortMenu.Values)
        {
            var entry = new DropdownMenuEntry<ShortMenu>(value: value, label: value.Label);
            shortMenuItems.Add(entry);
        }
        Widget BuildMenuAnchor(EdgeInsetsGeometry? expandedInsets = null)
        {
            return new MaterialApp(home: new Scaffold(body: SizedBox.Square(
                dimension: parentWidth,
                child: new DropdownMenu<ShortMenu>(
                    expandedInsets: expandedInsets,
                    dropdownMenuEntries: shortMenuItems))));
        }

        // By default, the width of the text field is determined by the menu children.
        tester.PumpWidget(BuildMenuAnchor());
        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<TextField>());
        Assert.Equal(136.0, box.Size.Width);

        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        Size buttonSize = tester.GetSize(FindMenuItemButton("I0"));
        Assert.Equal(136.0, buttonSize.Width);

        // If expandedInsets is not zero, the width of the text field should be adjusted
        // based on the EdgeInsets.left and EdgeInsets.right. The top and bottom values
        // will be ignored.
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildMenuAnchor(expandedInsets: EdgeInsets.Only(left: 35.0, top: 50.0, right: 20.0)));
        box = tester.FirstRenderObject<RenderBox>(Find.ByType<TextField>());
        Assert.Equal(parentWidth - 35.0 - 20.0, box.Size.Width);
        Rect containerRect = tester.GetRect(Find.ByType<SizedBox>().First);
        Rect dropdownMenuRect = tester.GetRect(Find.ByType<TextField>());
        Assert.Equal(containerRect.Top, dropdownMenuRect.Top);

        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        buttonSize = tester.GetSize(FindMenuItemButton("I0"));
        Assert.Equal(parentWidth - 35.0 - 20.0, buttonSize.Width);

        // Regression test for https://github.com/flutter/flutter/issues/151769.
        // If expandedInsets is not zero, the width of the text field should be adjusted
        // based on the EdgeInsets.end and EdgeInsets.start. The top and bottom values
        // will be ignored.
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildMenuAnchor(expandedInsets: EdgeInsetsDirectional.Only(
            start: 35.0,
            top: 50.0,
            end: 20.0)));
        box = tester.FirstRenderObject<RenderBox>(Find.ByType<TextField>());
        Assert.Equal(parentWidth - 35.0 - 20.0, box.Size.Width);
        containerRect = tester.GetRect(Find.ByType<SizedBox>().First);
        dropdownMenuRect = tester.GetRect(Find.ByType<TextField>());
        Assert.Equal(containerRect.Top, dropdownMenuRect.Top);

        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        buttonSize = tester.GetSize(FindMenuItemButton("I0"));
        Assert.Equal(parentWidth - 35.0 - 20.0, buttonSize.Width);
    }

    // Regression test for https://github.com/flutter/flutter/issues/176501
    [Fact(DisplayName = "_RenderDropdownMenuBody.computeDryLayout does not access this.constraints")]
    public void RenderDropdownMenuBodyComputeDryLayoutDoesNotAccessThisConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        tester
            .PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Center(child: new TestDryLayout(child: new DropdownMenu<int?>(dropdownMenuEntries: [
            new DropdownMenuEntry<int?>(value: 1, label: "One"),
            new DropdownMenuEntry<int?>(value: 2, label: "Two")
        ]))))));

        // The test passes if no exception is thrown during the layout phase.
        Assert.Null(tester.TakeException());
        Finds.OneWidget(Find.ByType<DropdownMenu<int?>>());
    }

    [Fact(DisplayName =
        "Material2 - The menuHeight property can be used to show a shorter scrollable menu list instead of the "
        + "complete list")]
    public void Material2TheMenuHeightPropertyCanBeUsedToShowAShorterScrollableMenuListInsteadOfTheComplet()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData(useMaterial3: false);
        tester.PumpWidget(BuildTest(themeData, MenuChildren));

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();

        Element firstItem = tester.Element(FindMenuItemButton("Item 0"));
        var firstBox = ((RenderBox)firstItem.RenderObject!);
        Offset topLeft = firstBox.LocalToGlobal(firstBox.Size.TopLeft(Offset.Zero));
        Element lastItem = tester.Element(FindMenuItemButton("Item 5"));
        var lastBox = ((RenderBox)lastItem.RenderObject!);
        Offset bottomRight = lastBox.LocalToGlobal(lastBox.Size.BottomRight(Offset.Zero));
        // height = height of MenuItemButton * 6 = 48 * 6
        Assert.Equal(288.0, bottomRight.Dy - topLeft.Dy);

        Finder menuView = Find.Ancestor(
            of: Find.ByType<SingleChildScrollView>(),
            matching: Find.ByType<Padding>()).First;
        Size menuViewSize = tester.GetSize(menuView);
        Assert.Equal(new Size(180.0, 304.0), menuViewSize); // 304 = 288 + vertical padding(2 * 8)

        // Constrains the menu height.
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildTest(themeData, MenuChildren, menuHeight: 100));
        tester.PumpAndSettle();

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();

        Finder updatedMenu = Find.Ancestor(
            of: Find.ByType<SingleChildScrollView>(),
            matching: Find.ByType<Padding>()).First;

        Size updatedMenuSize = tester.GetSize(updatedMenu);
        Assert.Equal(new Size(180.0, 100.0), updatedMenuSize);
    }

    [Fact(DisplayName =
        "Material3 - The menuHeight property can be used to show a shorter scrollable menu list instead of the "
        + "complete list")]
    public void Material3TheMenuHeightPropertyCanBeUsedToShowAShorterScrollableMenuListInsteadOfTheComplet()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(BuildTest(themeData, MenuChildren));

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();

        Element firstItem = tester.Element(FindMenuItemButton("Item 0"));
        var firstBox = ((RenderBox)firstItem.RenderObject!);
        Offset topLeft = firstBox.LocalToGlobal(firstBox.Size.TopLeft(Offset.Zero));
        Element lastItem = tester.Element(FindMenuItemButton("Item 5"));
        var lastBox = ((RenderBox)lastItem.RenderObject!);
        Offset bottomRight = lastBox.LocalToGlobal(lastBox.Size.BottomRight(Offset.Zero));
        // height = height of MenuItemButton * 6 = 48 * 6
        Assert.Equal(288.0, bottomRight.Dy - topLeft.Dy);

        Finder menuView = Find.Ancestor(
            of: Find.ByType<SingleChildScrollView>(),
            matching: Find.ByType<Padding>()).First;
        Size menuViewSize = tester.GetSize(menuView);
        Assert.Equal(304.0, menuViewSize.Height); // 304 = 288 + vertical padding(2 * 8)

        // Constrains the menu height.
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildTest(themeData, MenuChildren, menuHeight: 100));
        tester.PumpAndSettle();

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();

        Finder updatedMenu = Find.Ancestor(
            of: Find.ByType<SingleChildScrollView>(),
            matching: Find.ByType<Padding>()).First;

        Size updatedMenuSize = tester.GetSize(updatedMenu);
        Assert.Equal(100.0, updatedMenuSize.Height);
    }

    [Fact(DisplayName = "The text in the menu button should be aligned with the text of the text field - LTR")]
    public void TheTextInTheMenuButtonShouldBeAlignedWithTheTextOfTheTextFieldLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        // Default text field (without leading icon).
        tester.PumpWidget(BuildTest(themeData, MenuChildren, label: new Text("label")));

        Finder label = Find.Text("label").First;
        Offset labelTopLeft = tester.GetTopLeft(label);

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();
        Finder itemText = Find.Text("Item 0").Last;
        Offset itemTextTopLeft = tester.GetTopLeft(itemText);

        Assert.Equal(itemTextTopLeft.Dx, labelTopLeft.Dx);

        // Test when the text field has a leading icon.
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildTest(
            themeData,
            MenuChildren,
            leadingIcon: new Icon(Icons.Search),
            label: new Text("label")));

        Finder leadingIcon = Find.WidgetWithIcon<SizedBox>(Icons.Search).Last;
        double iconWidth = tester.GetSize(leadingIcon).Width;
        Finder updatedLabel = Find.Text("label").First;
        Offset updatedLabelTopLeft = tester.GetTopLeft(updatedLabel);

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();
        Finder updatedItemText = Find.Text("Item 0").Last;
        Offset updatedItemTextTopLeft = tester.GetTopLeft(updatedItemText);

        Assert.Equal(updatedItemTextTopLeft.Dx, updatedLabelTopLeft.Dx);
        Assert.Equal(iconWidth + LeadingIconToInputPadding, updatedLabelTopLeft.Dx);

        // Test when then leading icon is a widget with a bigger size.
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildTest(
            themeData,
            MenuChildren,
            leadingIcon: new SizedBox(width: 75.0, child: new Icon(Icons.Search)),
            label: new Text("label")));

        Finder largeLeadingIcon = Find.WidgetWithIcon<SizedBox>(Icons.Search).Last;
        double largeIconWidth = tester.GetSize(largeLeadingIcon).Width;
        Finder updatedLabel1 = Find.Text("label").First;
        Offset updatedLabelTopLeft1 = tester.GetTopLeft(updatedLabel1);

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();
        Finder updatedItemText1 = Find.Text("Item 0").Last;
        Offset updatedItemTextTopLeft1 = tester.GetTopLeft(updatedItemText1);

        Assert.Equal(updatedItemTextTopLeft1.Dx, updatedLabelTopLeft1.Dx);
        Assert.Equal(largeIconWidth + LeadingIconToInputPadding, updatedLabelTopLeft1.Dx);
    }

    [Fact(DisplayName = "The text in the menu button should be aligned with the text of the text field - RTL")]
    public void TheTextInTheMenuButtonShouldBeAlignedWithTheTextOfTheTextFieldRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        // Default text field (without leading icon).
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new DropdownMenu<TestMenu>(label: new Text("label"), dropdownMenuEntries: MenuChildren)))));

        Finder label = Find.Text("label").First;
        Offset labelTopRight = tester.GetTopRight(label);

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();
        Finder itemText = Find.Text("Item 0").Last;
        Offset itemTextTopRight = tester.GetTopRight(itemText);

        Assert.Equal(itemTextTopRight.Dx, labelTopRight.Dx);

        // Test when the text field has a leading icon.
        tester.PumpWidget(new Container());
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new DropdownMenu<TestMenu>(
                    leadingIcon: new Icon(Icons.Search),
                    label: new Text("label"),
                    dropdownMenuEntries: MenuChildren)))));
        tester.Pump();

        Finder leadingIcon = Find.WidgetWithIcon<SizedBox>(Icons.Search).Last;
        double iconWidth = tester.GetSize(leadingIcon).Width;
        Offset dropdownMenuTopRight = tester.GetTopRight(Find.ByType<DropdownMenu<TestMenu>>());
        Finder updatedLabel = Find.Text("label").First;
        Offset updatedLabelTopRight = tester.GetTopRight(updatedLabel);

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();
        Finder updatedItemText = Find.Text("Item 0").Last;
        Offset updatedItemTextTopRight = tester.GetTopRight(updatedItemText);

        Assert.Equal(updatedItemTextTopRight.Dx, updatedLabelTopRight.Dx);
        Assert.Equal(dropdownMenuTopRight.Dx - iconWidth - LeadingIconToInputPadding, updatedLabelTopRight.Dx);

        // Test when then leading icon is a widget with a bigger size.
        tester.PumpWidget(new Container());
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new DropdownMenu<TestMenu>(
                    leadingIcon: new SizedBox(width: 75.0, child: new Icon(Icons.Search)),
                    label: new Text("label"),
                    dropdownMenuEntries: MenuChildren)))));
        tester.Pump();

        Finder largeLeadingIcon = Find.WidgetWithIcon<SizedBox>(Icons.Search).Last;
        double largeIconWidth = tester.GetSize(largeLeadingIcon).Width;
        Offset updatedDropdownMenuTopRight = tester.GetTopRight(Find.ByType<DropdownMenu<TestMenu>>());
        Finder updatedLabel1 = Find.Text("label").First;
        Offset updatedLabelTopRight1 = tester.GetTopRight(updatedLabel1);

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();
        Finder updatedItemText1 = Find.Text("Item 0").Last;
        Offset updatedItemTextTopRight1 = tester.GetTopRight(updatedItemText1);

        Assert.Equal(updatedItemTextTopRight1.Dx, updatedLabelTopRight1.Dx);
        Assert.Equal(
            updatedDropdownMenuTopRight.Dx - largeIconWidth - LeadingIconToInputPadding,
            updatedLabelTopRight1.Dx);
    }

    [Fact(DisplayName = "DropdownMenu has default trailing icon button")]
    public void DropdownMenuHasDefaultTrailingIconButton()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(BuildTest(themeData, MenuChildren));
        tester.Pump();

        Finder iconButton = Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First;
        Finds.OneWidget(iconButton);

        tester.Tap(iconButton);
        tester.Pump();

        Finder menuMaterial = Find.Ancestor(
            of: FindMenuItemButton(TestMenu.MainMenu0.Label),
            matching: Find.ByType<Material.Material>()).Last;
        Finds.OneWidget(menuMaterial);
    }

    [Fact(DisplayName = "Trailing IconButton height respects InputDecorationTheme.suffixIconConstraints")]
    public void TrailingIconButtonHeightRespectsInputDecorationThemeSuffixIconConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();

        // Default suffix icon constraints.
        tester.PumpWidget(BuildTest(themeData, MenuChildren));
        tester.Pump();

        Finder iconButton = Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First;
        Assert.Equal(new Size(48, 48), tester.GetSize(iconButton));

        // Custom suffix icon constraints.
        tester.PumpWidget(BuildTest(
            themeData,
            MenuChildren,
            decorationTheme: new InputDecorationThemeData(suffixIconConstraints: new BoxConstraints(
                MinWidth: 66,
                MinHeight: 62))));
        tester.Pump();

        Assert.Equal(new Size(66, 62), tester.GetSize(iconButton));
    }

    [Fact(DisplayName = "InputDecorationTheme.isCollapsed reduces height")]
    public void InputDecorationThemeIsCollapsedReducesHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();

        // Default height.
        tester.PumpWidget(BuildTest(themeData, MenuChildren));
        tester.Pump();

        Finder textField = Find.ByType<TextField>().First;
        Assert.Equal(56.0, tester.GetSize(textField).Height);

        // Collapsed height.
        tester.PumpWidget(BuildTest(
            themeData,
            MenuChildren,
            decorationTheme: new InputDecorationThemeData(isCollapsed: true)));
        tester.Pump();

        Assert.Equal(48.0, tester.GetSize(textField).Height); // IconButton min height.

        // Collapsed height with custom suffix icon constraints.
        tester.PumpWidget(BuildTest(
            themeData,
            MenuChildren,
            decorationTheme: new InputDecorationThemeData(
                isCollapsed: true,
                suffixIconConstraints: new BoxConstraints(MaxWidth: 24, MaxHeight: 24))));
        tester.Pump();

        Assert.Equal(24.0, tester.GetSize(textField).Height);
    }

    [Fact(DisplayName = "Do not crash when resize window during menu opening")]
    public void DoNotCrashWhenResizeWindowDuringMenuOpening()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new StatefulBuilder(builder: (context, _) =>
            {
                return new DropdownMenu<TestMenu>(
                    width: MediaQuery.WidthOf(context),
                    dropdownMenuEntries: MenuChildren);
            }))));

        Finder iconButton = Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First;
        Finds.OneWidget(iconButton);

        tester.Tap(iconButton);
        tester.Pump();

        Finds.OneWidget(FindMenuItemButton(TestMenu.MainMenu0.Label));

        // didChangeMetrics
        tester.View.PhysicalSize = new Size(700.0, 700.0);
        tester.Pump();
    }

    [Fact(DisplayName = "DropdownMenu can customize trailing icon button")]
    public void DropdownMenuCanCustomizeTrailingIconButton()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                trailingIcon: new Icon(Icons.AcUnit),
                dropdownMenuEntries: MenuChildren))));
        tester.Pump();

        Finder iconButton = Find.WidgetWithIcon<IconButton>(Icons.AcUnit).First;
        Finds.OneWidget(iconButton);

        tester.Tap(iconButton);
        tester.Pump();

        Finder menuMaterial = Find.Ancestor(
            of: FindMenuItemButton(TestMenu.MainMenu0.Label),
            matching: Find.ByType<Material.Material>()).Last;
        Finds.OneWidget(menuMaterial);
    }

    // Regression test for https://github.com/flutter/flutter/issues/147253.
    [Fact(DisplayName = "Down key and up key can navigate while focused when a label text contains another label text")]
    public void DownKeyAndUpKeyCanNavigateWhileFocusedWhenALabelTextContainsAnotherLabelText()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<int?>(
                requestFocusOnTap: true,
                dropdownMenuEntries: [
                    new DropdownMenuEntry<int?>(value: 0, label: "ABC"),
                    new DropdownMenuEntry<int?>(value: 1, label: "AB"),
                    new DropdownMenuEntry<int?>(value: 2, label: "ABCD")
                ]))));

        tester.Tap(Find.ByType<DropdownMenu<int?>>());
        tester.Pump();

        // Press down key three times, the highlight should move to the next item each time.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.True(IsItemHighlighted(tester, themeData, "ABC"));

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.True(IsItemHighlighted(tester, themeData, "AB"));

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.True(IsItemHighlighted(tester, themeData, "ABCD"));

        // Press up key two times, the highlight should up each time.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.True(IsItemHighlighted(tester, themeData, "AB"));

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.True(IsItemHighlighted(tester, themeData, "ABC"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/151878.
    [Fact(DisplayName = "Searching for non matching item does not crash")]
    public void SearchingForNonMatchingItemDoesNotCrash()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            enableFilter: true,
            requestFocusOnTap: true,
            dropdownMenuEntries: MenuChildren))));

        // Open the menu.
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();
        tester.EnterText(Find.ByType<TextField>().First, "Me");
        tester.Pump();
        tester.EnterText(Find.ByType<TextField>().First, "Meu");
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/152375.
    [Fact(DisplayName =
        "Down key and up key can navigate while focused when a label text contains another label text using "
        + "customized search algorithm")]
    public void DownKeyAndUpKeyCanNavigateWhileFocusedWhenALabelTextContainsAnotherLabelTextUsingCustomize()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<int?>(
                requestFocusOnTap: true,
                searchCallback: (entries, query) =>
                {
                    if (query.Length == 0)
                    {
                        return null;
                    }
                    int index = entries.ToList().FindIndex(entry => entry.Label.Contains(query));
                    return index != -1 ? index : null;
                },
                dropdownMenuEntries: [
                    new DropdownMenuEntry<int?>(value: 0, label: "ABC"),
                    new DropdownMenuEntry<int?>(value: 1, label: "AB"),
                    new DropdownMenuEntry<int?>(value: 2, label: "ABCD")
                ]))));

        tester.Tap(Find.ByType<DropdownMenu<int?>>());
        tester.Pump();

        // Press down key three times, the highlight should move to the next item each time.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.True(IsItemHighlighted(tester, themeData, "ABC"));

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.True(IsItemHighlighted(tester, themeData, "AB"));

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.True(IsItemHighlighted(tester, themeData, "ABCD"));

        // Press up key two times, the highlight should up each time.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.True(IsItemHighlighted(tester, themeData, "AB"));

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.True(IsItemHighlighted(tester, themeData, "ABC"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/152375.
    [Fact(DisplayName = "Searching can highlight entry after keyboard navigation while focused")]
    public void SearchingCanHighlightEntryAfterKeyboardNavigationWhileFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                requestFocusOnTap: true,
                dropdownMenuEntries: MenuChildren))));

        // Open the menu and highlight the first item.
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        // Search for the last item.
        string searchedLabel = MenuChildren.Last().Label;
        tester.EnterText(Find.ByType<TextField>().First, searchedLabel);
        tester.Pump();
        // The corresponding menu entry is highlighted.
        Assert.True(IsItemHighlighted(tester, themeData, searchedLabel));
    }

    [Fact(DisplayName = "The text input should match the label of the menu item when pressing down key while focused")]
    public void TheTextInputShouldMatchTheLabelOfTheMenuItemWhenPressingDownKeyWhileFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                requestFocusOnTap: true,
                dropdownMenuEntries: MenuChildren))));

        // Open the menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Finds.OneWidget(Find.WidgetWithText<TextField>("Item 0"));

        // Press down key one more time to the next item.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Finds.OneWidget(Find.WidgetWithText<TextField>("Menu 1"));

        // Press down to the next item.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Finds.OneWidget(Find.WidgetWithText<TextField>("Item 2"));
    }

    [Fact(DisplayName = "The text input should match the label of the menu item when pressing up key while focused")]
    public void TheTextInputShouldMatchTheLabelOfTheMenuItemWhenPressingUpKeyWhileFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                requestFocusOnTap: true,
                dropdownMenuEntries: MenuChildren))));

        // Open the menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Finds.OneWidget(Find.WidgetWithText<TextField>("Item 5"));

        // Press up key one more time to the upper item.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Finds.OneWidget(Find.WidgetWithText<TextField>("Item 4"));

        // Press up to the upper item.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Finds.OneWidget(Find.WidgetWithText<TextField>("Item 3"));
    }

    [Fact(DisplayName = "Disabled button will be skipped while pressing up/down key while focused")]
    public void DisabledButtonWillBeSkippedWhilePressingUpDownKeyWhileFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        List<DropdownMenuEntry<TestMenu>> menuWithDisabledItems = [
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu0, label: "Item 0"),
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu1, label: "Item 1", enabled: false),
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu2, label: "Item 2", enabled: false),
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu3, label: "Item 3"),
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu4, label: "Item 4"),
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu5, label: "Item 5", enabled: false)
        ];
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                requestFocusOnTap: true,
                dropdownMenuEntries: menuWithDisabledItems))));
        tester.Pump();

        // Open the menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();

        // First item is highlighted as it's enabled.
        Assert.True(IsItemHighlighted(tester, themeData, "Item 0"));

        // Continue to press down key. Item 3 should be highlighted as Menu 1 and Item 2 are both
        // disabled.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        Assert.True(IsItemHighlighted(tester, themeData, "Item 3"));
    }

    [Fact(DisplayName = "Searching is enabled by default if initialSelection is non null")]
    public void SearchingIsEnabledByDefaultIfInitialSelectionIsNonNull()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                requestFocusOnTap: true,
                initialSelection: TestMenu.MainMenu1,
                dropdownMenuEntries: MenuChildren))));

        // Open the menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        // Initial selection (Menu 1) button is highlighted.
        Assert.True(IsItemHighlighted(tester, themeData, "Menu 1"));
    }

    [Fact(DisplayName = "Highlight can move up/down starting from the searching result while focused")]
    public void HighlightCanMoveUpDownStartingFromTheSearchingResultWhileFocused()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                requestFocusOnTap: true,
                dropdownMenuEntries: MenuChildren))));

        // Open the menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();
        tester.EnterText(Find.ByType<TextField>().First, "Menu 1");
        tester.PumpAndSettle();
        Assert.True(IsItemHighlighted(tester, themeData, "Menu 1"));

        // Press up to the upper item (Item 0).
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.WidgetWithText<TextField>("Item 0"));
        Assert.True(IsItemHighlighted(tester, themeData, "Item 0"));

        // Continue to move up to the last item (Item 5).
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.WidgetWithText<TextField>("Item 5"));
        Assert.True(IsItemHighlighted(tester, themeData, "Item 5"));
    }

    [Fact(DisplayName = "Filtering is disabled by default")]
    public void FilteringIsDisabledByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                requestFocusOnTap: true,
                dropdownMenuEntries: MenuChildren))));

        // Open the menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        tester.EnterText(Find.ByType<TextField>().First, "Menu 1");
        tester.PumpAndSettle();
        foreach (TestMenu menu in TestMenu.Values)
        {
            // One is layout for the _DropdownMenuBody, the other one is the real button item in the menu.
            Finds.NWidgets(Find.WidgetWithText<MenuItemButton>(menu.Label), 2);
        }
    }

    [Fact(DisplayName = "Enable filtering")]
    public void EnableFiltering()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                requestFocusOnTap: true,
                enableFilter: true,
                dropdownMenuEntries: MenuChildren))));

        // Open the menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        tester.EnterText(Find.ByType<TextField>().First, "Menu 1");
        tester.PumpAndSettle();
        foreach (TestMenu menu in TestMenu.Values)
        {
            // 'Menu 1' should be 2, other items should only find one.
            if (menu.Label == TestMenu.MainMenu1.Label)
            {
                Finds.NWidgets(Find.WidgetWithText<MenuItemButton>(menu.Label), 2);
            }
            else
            {
                Finds.OneWidget(Find.WidgetWithText<MenuItemButton>(menu.Label));
            }
        }
    }

    [Fact(DisplayName = "Enable filtering with custom filter callback that filter text case sensitive")]
    public void EnableFilteringWithCustomFilterCallbackThatFilterTextCaseSensitive()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Scaffold(body: new DropdownMenu<TestMenu>(
                requestFocusOnTap: true,
                enableFilter: true,
                filterCallback: (entries, filter) =>
                {
                    return entries.Where(element => element.Label.Contains(filter)).ToList();
                },
                dropdownMenuEntries: MenuChildren,
                controller: controller))));

        // Open the menu.
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        tester.EnterText(Find.ByType<TextField>().First, "item");
        Assert.Equal("item", controller.Text);
        tester.PumpAndSettle();
        foreach (TestMenu menu in TestMenu.Values)
        {
            Finds.Nothing(FindMenuItemButton(menu.Label).HitTestable());
        }

        tester.EnterText(Find.ByType<TextField>().First, "Item");
        Assert.Equal("Item", controller.Text);
        tester.PumpAndSettle();
        Finds.OneWidget(FindMenuItemButton("Item 0").HitTestable());
        Finds.Nothing(FindMenuItemButton("Menu 1").HitTestable());
        Finds.OneWidget(FindMenuItemButton("Item 2").HitTestable());
        Finds.OneWidget(FindMenuItemButton("Item 3").HitTestable());
        Finds.OneWidget(FindMenuItemButton("Item 4").HitTestable());
        Finds.OneWidget(FindMenuItemButton("Item 5").HitTestable());
    }

    [DebugOnlyFact(DisplayName =
        "Throw assertion error when enable filtering with custom filter callback and enableFilter set on False")]
    public void ThrowAssertionErrorWhenEnableFilteringWithCustomFilterCallbackAndEnableFilterSetOnFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        Assert.Throws<AssertionError>(() =>
        {
            new MaterialApp(
                theme: themeData,
                home: new Scaffold(body: new DropdownMenu<TestMenu>(
                    requestFocusOnTap: true,
                    filterCallback: (entries, filter) =>
                    {
                        return entries.Where(element => element.Label.Contains(filter)).ToList();
                    },
                    dropdownMenuEntries: MenuChildren,
                    controller: controller)));
        });
    }

    [Fact(DisplayName = "The controller can access the value in the input field")]
    public void TheControllerCanAccessTheValueInTheInputField()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new StatefulBuilder(builder: (_, _) =>
            {
                return new Scaffold(body: new DropdownMenu<TestMenu>(
                    requestFocusOnTap: true,
                    enableFilter: true,
                    dropdownMenuEntries: MenuChildren,
                    controller: controller));
            })));

        // Open the menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();
        Finder item3 = FindMenuItemButton("Item 3");
        tester.Tap(item3);
        tester.PumpAndSettle();

        Assert.Equal("Item 3", controller.Text);

        tester.EnterText(Find.ByType<TextField>().First, "New Item");
        Assert.Equal("New Item", controller.Text);
    }

    [Theory(DisplayName = "The onSelected gets called only when a selection is made")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TheOnSelectedGetsCalledOnlyWhenASelectionIsMade(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        int selectionCount = 0;

        var themeData = new ThemeData();
        List<DropdownMenuEntry<TestMenu>> menuWithDisabledItems = [
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu0, label: "Item 0"),
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu1, label: "Item 1", enabled: false),
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu2, label: "Item 2"),
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu3, label: "Item 3")
        ];
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Scaffold(body: new DropdownMenu<TestMenu>(
                    dropdownMenuEntries: menuWithDisabledItems,
                    controller: controller,
                    onSelected: _ =>
                    {
                        setState(() =>
                        {
                            selectionCount++;
                        });
                    }));
            })));

        // Open the menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();
        bool isMobile = themeData.Platform switch
        {
            TargetPlatform.Android or TargetPlatform.IOS or TargetPlatform.Fuchsia => true,
            TargetPlatform.MacOS or TargetPlatform.Linux or TargetPlatform.Windows => false,
        };
        int expectedCount = 1;

        // Test onSelected on key press
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();

        // On mobile platforms, the TextField cannot gain focus by default; the focus is
        // on a FocusNode specifically used for keyboard navigation. Therefore,
        // LogicalKeyboardKey.enter should be used.
        if (isMobile)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        }
        else
        {
            tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        }
        tester.PumpAndSettle();
        Assert.Equal(expectedCount, selectionCount);

        // Open the menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        // Disabled item doesn't trigger onSelected callback.
        Finder item1 = FindMenuItemButton("Item 1");
        tester.Tap(item1);
        tester.PumpAndSettle();

        Assert.Equal("Item 0", controller.Text);
        Assert.Equal(expectedCount, selectionCount);

        Finder item2 = FindMenuItemButton("Item 2");
        tester.Tap(item2);
        tester.PumpAndSettle();

        Assert.Equal("Item 2", controller.Text);
        Assert.Equal(++expectedCount, selectionCount);

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();
        Finder item3 = FindMenuItemButton("Item 3");
        tester.Tap(item3);
        tester.PumpAndSettle();

        Assert.Equal("Item 3", controller.Text);
        Assert.Equal(++expectedCount, selectionCount);

        // On desktop platforms, when typing something in the text field without selecting any of the
        // options,
        // the onSelected should not be called.
        if (!isMobile)
        {
            tester.EnterText(Find.ByType<TextField>().First, "New Item");
            Assert.Equal("New Item", controller.Text);
            Assert.Equal(expectedCount, selectionCount);
            Finds.OneWidget(Find.WidgetWithText<TextField>("New Item"));
            tester.EnterText(Find.ByType<TextField>().First, "");
            Assert.Equal(expectedCount, selectionCount);
            Assert.True(controller.Text.Length == 0);
        }
    }

    [Fact(DisplayName = "The selectedValue gives an initial text and highlights the according item")]
    public void TheSelectedValueGivesAnInitialTextAndHighlightsTheAccordingItem()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new StatefulBuilder(builder: (_, _) =>
            {
                return new Scaffold(body: new DropdownMenu<TestMenu>(
                    initialSelection: TestMenu.MainMenu3,
                    dropdownMenuEntries: MenuChildren,
                    controller: controller));
            })));

        Finds.OneWidget(Find.WidgetWithText<TextField>("Item 3"));

        // Open the menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        // Validate the item 3 is highlighted.
        Assert.True(IsItemHighlighted(tester, themeData, "Item 3"));
    }

    [Fact(DisplayName =
        "When the initial selection matches a menu entry, the text field displays the corresponding value")]
    public void WhenTheInitialSelectionMatchesAMenuEntryTheTextFieldDisplaysTheCorrespondingValue()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, _) =>
        {
            return new Scaffold(body: new DropdownMenu<TestMenu>(
                initialSelection: TestMenu.MainMenu3,
                dropdownMenuEntries: MenuChildren,
                controller: controller));
        })));

        Assert.Equal(TestMenu.MainMenu3.Label, controller.Text);
    }

    [Fact(DisplayName = "Text field is empty when the initial selection does not match any menu entries")]
    public void TextFieldIsEmptyWhenTheInitialSelectionDoesNotMatchAnyMenuEntries()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, _) =>
        {
            return new Scaffold(body: new DropdownMenu<TestMenu>(
                initialSelection: TestMenu.MainMenu3,
                dropdownMenuEntries: MenuChildren.GetRange(0, 1).ToList(),
                controller: controller));
        })));

        Assert.Empty(controller.Text);
    }

    [Fact(DisplayName = "Text field content is not cleared when the initial selection does not match any menu entries")]
    public void TextFieldContentIsNotClearedWhenTheInitialSelectionDoesNotMatchAnyMenuEntries()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "Flutter");
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, _) =>
        {
            return new Scaffold(body: new DropdownMenu<TestMenu>(
                initialSelection: TestMenu.MainMenu3,
                dropdownMenuEntries: MenuChildren.GetRange(0, 1).ToList(),
                controller: controller));
        })));

        Assert.Equal("Flutter", controller.Text);
    }

    [Theory(DisplayName = "The default text input field should not be focused on mobile platforms when it is tapped")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TheDefaultTextInputFieldShouldNotBeFocusedOnMobilePlatformsWhenItIsTapped(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();

        Widget BuildDropdownMenu() =>
            new MaterialApp(
                theme: themeData,
                home: new Scaffold(body: new Column(children: [
                    new DropdownMenu<TestMenu>(dropdownMenuEntries: MenuChildren)
                ])));

        // Test default condition.
        tester.PumpWidget(BuildDropdownMenu());
        tester.Pump();

        Finder textFieldFinder = Find.ByType<TextField>();
        TextField result = tester.Widget<TextField>(textFieldFinder);
        Assert.False(result.CanRequestFocus);
    }

    [Theory(DisplayName = "The text input field should be focused on desktop platforms when it is tapped")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void TheTextInputFieldShouldBeFocusedOnDesktopPlatformsWhenItIsTapped(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();

        Widget BuildDropdownMenu() =>
            new MaterialApp(
                theme: themeData,
                home: new Scaffold(body: new Column(children: [
                    new DropdownMenu<TestMenu>(dropdownMenuEntries: MenuChildren)
                ])));

        tester.PumpWidget(BuildDropdownMenu());
        tester.Pump();

        Finder textFieldFinder = Find.ByType<TextField>();
        TextField result = tester.Widget<TextField>(textFieldFinder);
        Assert.True(result.CanRequestFocus);
    }

    [Theory(DisplayName =
        "If requestFocusOnTap is true, the text input field can request focus, otherwise it cannot request focus")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void IfRequestFocusOnTapIsTrueTheTextInputFieldCanRequestFocusOtherwiseItCannotRequestFocus(
        TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();

        Widget BuildDropdownMenu(bool requestFocusOnTap) =>
            new MaterialApp(
                theme: themeData,
                home: new Scaffold(body: new Column(children: [
                    new DropdownMenu<TestMenu>(
                        requestFocusOnTap: requestFocusOnTap,
                        dropdownMenuEntries: MenuChildren)
                ])));

        // Set requestFocusOnTap to true.
        tester.PumpWidget(BuildDropdownMenu(requestFocusOnTap: true));
        tester.Pump();

        Finder textFieldFinder = Find.ByType<TextField>();
        TextField textField = tester.Widget<TextField>(textFieldFinder);
        Assert.True(textField.CanRequestFocus);
        // Open the dropdown menu.
        tester.Tap(textFieldFinder);
        tester.Pump();
        // Make a selection.
        tester.Tap(FindMenuItemButton("Item 0"));
        tester.Pump();
        Finds.OneWidget(FindMenuItemButton("Item 0"));

        // Set requestFocusOnTap to false.
        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildDropdownMenu(requestFocusOnTap: false));
        tester.PumpAndSettle();

        Finder textFieldFinder1 = Find.ByType<TextField>();
        TextField textField1 = tester.Widget<TextField>(textFieldFinder1);
        Assert.False(textField1.CanRequestFocus);
        // Open the dropdown menu.
        tester.Tap(textFieldFinder1);
        tester.Pump();
        // Make a selection.
        tester.Tap(FindMenuItemButton("Item 0"));
        tester.Pump();
        Finds.OneWidget(Find.WidgetWithText<TextField>("Item 0"));
    }

    [DebugOnlyFact(DisplayName = "If requestFocusOnTap is false, the mouse cursor should be clickable when hovered")]
    public void IfRequestFocusOnTapIsFalseTheMouseCursorShouldBeClickableWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildDropdownMenu() =>
            new MaterialApp(home: new Scaffold(body: new Column(children: [
                new DropdownMenu<TestMenu>(requestFocusOnTap: false, dropdownMenuEntries: MenuChildren)
            ])));

        tester.PumpWidget(BuildDropdownMenu());
        tester.PumpAndSettle();

        Finder textFieldFinder = Find.ByType<TextField>();
        TextField textField = tester.Widget<TextField>(textFieldFinder);
        Assert.False(textField.CanRequestFocus);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(textFieldFinder));
        Assert.Equal(
            SystemMouseCursors.Click,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [DebugOnlyFact(DisplayName = "If enabled is false, the mouse cursor should be deferred when hovered")]
    public void IfEnabledIsFalseTheMouseCursorShouldBeDeferredWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildDropdownMenu(bool enabled = true, bool? requestFocusOnTap = null)
        {
            return new MaterialApp(home: new Scaffold(body: new Column(children: [
                new DropdownMenu<TestMenu>(
                    enabled: enabled,
                    requestFocusOnTap: requestFocusOnTap,
                    dropdownMenuEntries: MenuChildren)
            ])));
        }

        // Check mouse cursor dropdown menu is disabled and requestFocusOnTap is true.
        tester.PumpWidget(BuildDropdownMenu(enabled: false, requestFocusOnTap: true));
        tester.PumpAndSettle();

        Finder textFieldFinder = Find.ByType<TextField>();
        TextField textField = tester.Widget<TextField>(textFieldFinder);
        Assert.True(textField.CanRequestFocus);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(textFieldFinder));
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Remove the pointer.
        gesture.RemovePointer();

        // Check mouse cursor dropdown menu is disabled and requestFocusOnTap is false.
        tester.PumpWidget(BuildDropdownMenu(enabled: false, requestFocusOnTap: false));
        tester.PumpAndSettle();

        textFieldFinder = Find.ByType<TextField>();
        textField = tester.Widget<TextField>(textFieldFinder);
        Assert.False(textField.CanRequestFocus);

        // Add a new pointer.
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(textFieldFinder));
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Remove the pointer.
        gesture.RemovePointer();

        // Check enabled dropdown menu updates the mouse cursor when hovered.
        tester.PumpWidget(BuildDropdownMenu(requestFocusOnTap: true));
        tester.PumpAndSettle();

        textFieldFinder = Find.ByType<TextField>();
        textField = tester.Widget<TextField>(textFieldFinder);
        Assert.True(textField.CanRequestFocus);

        // Add a new pointer.
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(textFieldFinder));
        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Fact(DisplayName = "Semantics does not include hint when input is not empty")]
    public void SemanticsDoesNotIncludeHintWhenInputIsNotEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        string hintText = "I am hintText";
        TestMenu? selectedValue = null;
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) => new MaterialApp(home: new Scaffold(
            body: new Center(child: new DropdownMenu<TestMenu>(
            requestFocusOnTap: true,
            dropdownMenuEntries: MenuChildren,
            hintText: hintText,
            onSelected: value =>
            {
                setState(() =>
                {
                    selectedValue = value;
                });
            },
            controller: controller))))));
        SemanticsNode node = tester.GetSemantics(Find.Text(hintText));

        Assert.Null(selectedValue?.Label);
        Assert.Equal(hintText, node.Label);
        Assert.Equal("", node.Value);

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();
        tester.Tap(FindMenuItemButton("Item 3"));
        tester.PumpAndSettle();
        Assert.Equal("Item 3", selectedValue?.Label);
        Assert.Equal("", node.Label);
        Assert.Equal("Item 3", node.Value);
    }

    [Fact(DisplayName = "Semantics does not include initial menu buttons")]
    public void SemanticsDoesNotIncludeInitialMenuButtons()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new DropdownMenu<TestMenu>(
            requestFocusOnTap: true,
            dropdownMenuEntries: MenuChildren,
            onSelected: _ => { },
            controller: controller)))));
        // The menu buttons should not be visible and should not be in the semantics tree.
        foreach (string label in TestMenu.Values.Select<TestMenu, string>(menu => menu.Label))
        {
            Finds.Nothing(Find.BySemanticsLabel(label));
        }

        // Open the menu.
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        tester.Pump();

        // The menu buttons should be visible and in the semantics tree.
        foreach (string label in TestMenu.Values.Select<TestMenu, string>(menu => menu.Label))
        {
            Finds.OneWidget(Find.BySemanticsLabel(label));
        }
    }

    [Fact(DisplayName = "helperText is not visible when errorText is not null")]
    public void HelperTextIsNotVisibleWhenErrorTextIsNotNull()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        string helperText = "I am helperText";
        string errorText = "I am errorText";

        Widget BuildFrame(bool hasError)
        {
            return new MaterialApp(
                theme: themeData,
                home: new Scaffold(body: new Center(child: new DropdownMenu<TestMenu>(
                    dropdownMenuEntries: MenuChildren,
                    helperText: helperText,
                    errorText: hasError ? errorText : null))));
        }

        tester.PumpWidget(BuildFrame(false));
        Finds.OneWidget(Find.Text(helperText));
        Finds.Nothing(Find.Text(errorText));

        tester.PumpWidget(BuildFrame(true));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(helperText));
        Finds.OneWidget(Find.Text(errorText));
    }

    [Fact(DisplayName = "DropdownMenu can respect helperText when helperText is not null")]
    public void DropdownMenuCanRespectHelperTextWhenHelperTextIsNotNull()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        string helperText = "I am helperText";

        Widget BuildFrame()
        {
            return new MaterialApp(
                theme: themeData,
                home: new Scaffold(body: new Center(child: new DropdownMenu<TestMenu>(
                    dropdownMenuEntries: MenuChildren,
                    helperText: helperText))));
        }

        tester.PumpWidget(BuildFrame());
        Finds.OneWidget(Find.Text(helperText));
    }

    [Fact(DisplayName = "DropdownMenu can respect errorText when errorText is not null")]
    public void DropdownMenuCanRespectErrorTextWhenErrorTextIsNotNull()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        string errorText = "I am errorText";

        Widget BuildFrame()
        {
            return new MaterialApp(
                theme: themeData,
                home: new Scaffold(body: new Center(child: new DropdownMenu<TestMenu>(
                    dropdownMenuEntries: MenuChildren,
                    errorText: errorText))));
        }

        tester.PumpWidget(BuildFrame());
        Finds.OneWidget(Find.Text(errorText));
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/131676.
    [Fact(DisplayName = "Material3 - DropdownMenu uses correct text styles")]
    public void Material3DropdownMenuUsesCorrectTextStyles()
    {
        using FrameworkDartTester tester = CreateTester();
        var inputTextThemeStyle = new TextStyle(
            FontSize: 18.5,
            FontStyle: FontStyle.Italic,
            WordSpacing: 1.2,
            Decoration: TextDecoration.LineThrough);
        var menuItemTextThemeStyle = new TextStyle(
            FontSize: 20.5,
            FontStyle: FontStyle.Italic,
            WordSpacing: 2.1,
            Decoration: TextDecoration.Underline);
        var themeData = new ThemeData(textTheme: new TextTheme(
            bodyLarge: inputTextThemeStyle,
            labelLarge: menuItemTextThemeStyle));
        tester.PumpWidget(BuildTest(themeData, MenuChildren));

        // Test input text style uses the TextTheme.bodyLarge.
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(inputTextThemeStyle.FontSize, editableText.Style.FontSize);
        Assert.Equal(inputTextThemeStyle.FontStyle, editableText.Style.FontStyle);
        Assert.Equal(inputTextThemeStyle.WordSpacing, editableText.Style.WordSpacing);
        Assert.Equal(inputTextThemeStyle.Decoration, editableText.Style.Decoration);

        // Open the menu.
        tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        tester.Pump();

        // Test menu item text style uses the TextTheme.labelLarge.
        Material.Material material = GetButtonMaterial(tester, TestMenu.MainMenu0.Label);
        Assert.Equal(menuItemTextThemeStyle.FontSize, material.TextStyle?.FontSize);
        Assert.Equal(menuItemTextThemeStyle.FontStyle, material.TextStyle?.FontStyle);
        Assert.Equal(menuItemTextThemeStyle.WordSpacing, material.TextStyle?.WordSpacing);
        Assert.Equal(menuItemTextThemeStyle.Decoration, material.TextStyle?.Decoration);
    }

    [Fact(DisplayName = "DropdownMenuEntry.labelWidget is Text that specifies maxLines 1 or 2")]
    public void DropdownMenuEntryLabelWidgetIsTextThatSpecifiesMaxLines1Or2()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/126882
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        Widget BuildFrame(int maxLines)
        {
            return new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
                key: new ValueKey<int>(maxLines),
                controller: controller,
                width: 100,
                dropdownMenuEntries: TestMenu.Values.Select<TestMenu, DropdownMenuEntry<TestMenu>>(item =>
                {
                    return new DropdownMenuEntry<TestMenu>(
                        value: item,
                        label: $"{item.Label} {LongText}",
                        labelWidget: new Text($"{item.Label} {LongText}", maxLines: maxLines));
                }).ToList())));
        }

        Finder FindMenuItemText(string label)
        {
            string labelText = $"{label} {LongText}";
            return Find.Descendant(of: FindMenuItemButton(labelText), matching: Find.ByType<Text>()).Last;
        }

        tester.PumpWidget(BuildFrame(maxLines: 1));
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());

        // Actual size varies a little on web platforms.
        Near(20, tester.GetSize(FindMenuItemText("Item 0")).Height, 0.05);
        Near(20, tester.GetSize(FindMenuItemText("Menu 1")).Height, 0.05);
        Near(20, tester.GetSize(FindMenuItemText("Item 2")).Height, 0.05);
        Near(20, tester.GetSize(FindMenuItemText("Item 3")).Height, 0.05);

        // Close the menu
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        Assert.Equal("", controller.Text); // nothing selected

        tester.PumpWidget(BuildFrame(maxLines: 2));
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());

        // Actual size varies a little on web platforms.
        Near(40, tester.GetSize(FindMenuItemText("Item 0")).Height, 0.05);
        Near(40, tester.GetSize(FindMenuItemText("Menu 1")).Height, 0.05);
        Near(40, tester.GetSize(FindMenuItemText("Item 2")).Height, 0.05);
        Near(40, tester.GetSize(FindMenuItemText("Item 3")).Height, 0.05);

        // Close the menu
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        Assert.Equal("", controller.Text); // nothing selected
    }

    [Fact(DisplayName = "onSelected gets called when a selection is made in a nested menu")]
    public void OnSelectedGetsCalledWhenASelectionIsMadeInANestedMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        int selectionCount = 0;

        var themeData = new ThemeData();
        List<DropdownMenuEntry<TestMenu>> menuWithDisabledItems = [
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu0, label: "Item 0")
        ];

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Scaffold(body: new MenuAnchor(
                    menuChildren: [
                        new DropdownMenu<TestMenu>(
                            dropdownMenuEntries: menuWithDisabledItems,
                            onSelected: _ =>
                            {
                                setState(() =>
                                {
                                    selectionCount++;
                                });
                            })
                    ],
                    builder: (_, controller, _) =>
                    {
                        return new IconButton(
                            icon: new Icon(Icons.SmartphoneRounded),
                            onPressed: () =>
                            {
                                controller.Open();
                            });
                    }));
            })));

        // Open the first menu
        tester.Tap(Find.ByType<IconButton>());
        tester.Pump();
        // Open the dropdown menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        Finder item1 = FindMenuItemButton("Item 0");
        tester.Tap(item1);
        tester.PumpAndSettle();

        Assert.Equal(1, selectionCount);
    }

    [Fact(DisplayName = "When onSelected is called and menu is closed, no textEditingController exception is thrown")]
    public void WhenOnSelectedIsCalledAndMenuIsClosedNoTextEditingControllerExceptionIsThrown()
    {
        using FrameworkDartTester tester = CreateTester();
        int selectionCount = 0;

        var themeData = new ThemeData();
        List<DropdownMenuEntry<TestMenu>> menuWithDisabledItems = [
            new DropdownMenuEntry<TestMenu>(value: TestMenu.MainMenu0, label: "Item 0")
        ];

        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Scaffold(body: new MenuAnchor(
                    menuChildren: [
                        new DropdownMenu<TestMenu>(
                            dropdownMenuEntries: menuWithDisabledItems,
                            onSelected: _ =>
                            {
                                setState(() =>
                                {
                                    selectionCount++;
                                });
                            })
                    ],
                    builder: (_, controller, _) =>
                    {
                        return new IconButton(
                            icon: new Icon(Icons.SmartphoneRounded),
                            onPressed: () =>
                            {
                                controller.Open();
                            });
                    }));
            })));

        // Open the first menu
        tester.Tap(Find.ByType<IconButton>());
        tester.Pump();
        // Open the dropdown menu
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        Finder item1 = FindMenuItemButton("Item 0");
        tester.Tap(item1);
        tester.PumpAndSettle();

        Assert.Equal(1, selectionCount);
        Assert.Null(tester.TakeException());
    }

    [Theory(DisplayName = "Menu shows scrollbar when height is limited")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void MenuShowsScrollbarWhenHeightIsLimited(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        List<DropdownMenuEntry<TestMenu>> menuItems = [
            new DropdownMenuEntry<TestMenu>(
                value: TestMenu.MainMenu0,
                label: "Item 0",
                style: MenuItemButton.StyleFrom(minimumSize: Size.FromHeight(1000)))
        ];

        tester.PumpWidget(
            new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(dropdownMenuEntries: menuItems))));

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<Scrollbar>());
    }

    [Fact(DisplayName = "DropdownMenu.focusNode can focus text input field")]
    public void DropdownMenuFocusNodeCanFocusTextInputField()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new DropdownMenu<string>(
                focusNode: focusNode,
                dropdownMenuEntries: [
                    new DropdownMenuEntry<string>(value: "Yolk", label: "Yolk"),
                    new DropdownMenuEntry<string>(value: "Eggbert", label: "Eggbert")
                ]))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<InputDecorator>());

        // Test input border when not focused.
        PaintAssert.Paints(box, PaintPattern.Paints.RRect(color: theme.ColorScheme.Outline));

        focusNode.RequestFocus();
        tester.Pump();
        // Advance input decorator animation.
        tester.Pump(Ms(200));

        box = tester.RenderObject<RenderBox>(Find.ByType<InputDecorator>());

        // Test input border when focused.
        PaintAssert.Paints(box, PaintPattern.Paints.RRect(color: theme.ColorScheme.Primary));
    }

    // Regression test for https://github.com/flutter/flutter/issues/131120.
    [Fact(DisplayName = "Focus traversal ignores non visible entries")]
    public void FocusTraversalIgnoresNonVisibleEntries()
    {
        using FrameworkDartTester tester = CreateTester();
        var buttonFocusNode = new FocusNode();
        var textFieldFocusNode = new FocusNode();
        AddTearDown(() => buttonFocusNode.Dispose());
        AddTearDown(() => textFieldFocusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Column(children: [
            new DropdownMenu<TestMenu>(dropdownMenuEntries: MenuChildren, focusNode: textFieldFocusNode),
            new ElevatedButton(focusNode: buttonFocusNode, onPressed: () => { }, child: new Text("Button"))
        ]))));

        // Move the focus to the dropdown trailing icon.
        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();
        Element iconButton = tester.FirstElement(Find.ByIcon(Icons.ArrowDropDown));
        Assert.True(Focus.Of(iconButton).HasFocus);

        // Move the focus to the text field.
        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();
        Assert.True(textFieldFocusNode.HasFocus);

        // Move the focus to the elevated button.
        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();
        Assert.True(buttonFocusNode.HasFocus);
    }

    [Fact(DisplayName = "DropdownMenu honors inputFormatters")]
    public void DropdownMenuHonorsInputFormatters()
    {
        using FrameworkDartTester tester = CreateTester();
        int called = 0;
        var formatter = TextInputFormatter.WithFunction((_, newValue) =>
        {
            called += 1;
            return newValue;
        });
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<string>(
            requestFocusOnTap: true,
            controller: controller,
            dropdownMenuEntries: [
                new DropdownMenuEntry<string>(value: "Blue", label: "Blue"),
                new DropdownMenuEntry<string>(value: "Green", label: "Green")
            ],
            inputFormatters: [formatter, FilteringTextInputFormatter.Deny(new Regex("[0-9]"))]))));

        EditableText.EditableTextState state = tester.FirstState<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.UpdateEditingValue(new TextEditingValue(text: "Blue"));
        Assert.Equal(1, called);
        Assert.Equal("Blue", controller.Text);

        state.UpdateEditingValue(new TextEditingValue(text: "Green"));
        Assert.Equal(2, called);
        Assert.Equal("Green", controller.Text);

        state.UpdateEditingValue(new TextEditingValue(text: "Green2"));
        Assert.Equal(3, called);
        Assert.Equal("Green", controller.Text);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/147076.
    [Fact(DisplayName = "Text field does not overflow parent")]
    public void TextFieldDoesNotOverflowParent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            width: 300,
            child: new DropdownMenu<int?>(dropdownMenuEntries: [
                new DropdownMenuEntry<int?>(
                    value: 0,
                    label: string.Concat(
                        Enumerable.Repeat("This is a long text that is multiplied by 4 so it can overflow. ", 4)))
            ])))));

        tester.Pump();
        RenderBox box = tester.FirstRenderObject<RenderBox>(Find.ByType<TextField>());
        Assert.Equal(300.0, box.Size.Width);
    }

    [Fact(DisplayName = "DropdownMenu allows customizing text field text align")]
    public void DropdownMenuAllowsCustomizingTextFieldTextAlign()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Column(children: [
            new DropdownMenu<int?>(dropdownMenuEntries: []),
            new DropdownMenu<int?>(textAlign: TextAlign.Center, dropdownMenuEntries: [])
        ]))));

        List<TextField> fields = tester.WidgetList<TextField>(Find.ByType<TextField>()).ToList();

        Assert.Equal(TextAlign.Start, fields[0].TextAlign);
        Assert.Equal(TextAlign.Center, fields[1].TextAlign);
    }

    [Fact(DisplayName = "DropdownMenu correctly sets keyboardType on TextField")]
    public void DropdownMenuCorrectlySetsKeyboardTypeOnTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SafeArea(child: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            keyboardType: TextInputType.Number)))));

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputType.Number, textField.KeyboardType);
    }

    [Fact(DisplayName = "DropdownMenu keyboardType defaults to TextInputType.text")]
    public void DropdownMenuKeyboardTypeDefaultsToTextInputTypeText()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new SafeArea(child: new DropdownMenu<TestMenu>(dropdownMenuEntries: MenuChildren)))));

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputType.Text, textField.KeyboardType);
    }

    [Fact(DisplayName = "DropdownMenu passes an alignmentOffset to MenuAnchor")]
    public void DropdownMenuPassesAnAlignmentOffsetToMenuAnchor()
    {
        using FrameworkDartTester tester = CreateTester();
        var alignmentOffset = new Offset(0, 16);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<string>(
            alignmentOffset: alignmentOffset,
            dropdownMenuEntries: [
                new DropdownMenuEntry<string>(value: "1", label: "One"),
                new DropdownMenuEntry<string>(value: "2", label: "Two")
            ]))));

        MenuAnchor menuAnchor = tester.Widget<MenuAnchor>(Find.ByType<MenuAnchor>());

        Assert.Equal(alignmentOffset, menuAnchor.AlignmentOffset);
    }

    [Fact(DisplayName = "DropdownMenu filter is disabled until text input")]
    public void DropdownMenuFilterIsDisabledUntilTextInput()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            requestFocusOnTap: true,
            enableFilter: true,
            initialSelection: MenuChildren[0].Value,
            dropdownMenuEntries: MenuChildren))));

        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();

        // All entries should be available, and two buttons should be found for each entry.
        // One is layout for the _DropdownMenuBody, the other one is the real button item in the menu.
        foreach (TestMenu menu in TestMenu.Values)
        {
            Finds.NWidgets(Find.WidgetWithText<MenuItemButton>(menu.Label), 2);
        }

        // Text input would enable the filter.
        tester.EnterText(Find.ByType<TextField>().First, "Menu 1");
        tester.PumpAndSettle();
        foreach (TestMenu menu in TestMenu.Values)
        {
            // 'Menu 1' should be 2, other items should only find one.
            if (menu.Label == TestMenu.MainMenu1.Label)
            {
                Finds.NWidgets(Find.WidgetWithText<MenuItemButton>(menu.Label), 2);
            }
            else
            {
                Finds.OneWidget(Find.WidgetWithText<MenuItemButton>(menu.Label));
            }
        }

        // Selecting an item would disable filter again.
        tester.Tap(FindMenuItemButton("Menu 1"));
        tester.PumpAndSettle();
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.PumpAndSettle();
        foreach (TestMenu menu in TestMenu.Values)
        {
            Finds.NWidgets(Find.WidgetWithText<MenuItemButton>(menu.Label), 2);
        }
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/151686.
    [Fact(DisplayName = "Setting DropdownMenu.requestFocusOnTap to false makes TextField a button")]
    public void SettingDropdownMenuRequestFocusOnTapToFalseMakesTextFieldAButton()
    {
        using FrameworkDartTester tester = CreateTester();
        string label = "Test";
        Widget BuildDropdownMenu(bool? requestFocusOnTap = null)
        {
            return new MaterialApp(home: new Scaffold(body: new Center(child: new DropdownMenu<TestMenu>(
                requestFocusOnTap: requestFocusOnTap,
                dropdownMenuEntries: MenuChildren,
                hintText: label))));
        }

        tester.PumpWidget(BuildDropdownMenu(requestFocusOnTap: true));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<TextField>()),
            MatchesSemantics(
                hasFocusAction: true,
                hasTapAction: true,
                isTextField: true,
                isFocusable: true,
                hasEnabledState: true,
                isEnabled: true,
                label: "Test",
                textDirection: TextDirection.Ltr,
                hasExpandedState: true));

        tester.PumpWidget(BuildDropdownMenu(requestFocusOnTap: false));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<TextField>()),
            MatchesSemantics(
                isButton: true,
                hasExpandedState: true,
                hasFocusAction: true,
                isTextField: true,
                isFocusable: true,
                hasEnabledState: true,
                isEnabled: true,
                label: "Test",
                isReadOnly: true,
                textDirection: TextDirection.Ltr));
    }

    // Regression test for https://github.com/flutter/flutter/issues/139269.
    [Fact(DisplayName = "DropdownMenu.closeBehavior controls menu closing behavior")]
    public void DropdownMenuCloseBehaviorControlsMenuClosingBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildDropdownMenu(DropdownMenuCloseBehavior closeBehavior = DropdownMenuCloseBehavior.All)
        {
            return new MaterialApp(home: new Scaffold(body: new MenuAnchor(
                menuChildren: [
                    new DropdownMenu<TestMenu>(closeBehavior: closeBehavior, dropdownMenuEntries: MenuChildren)
                ],
                child: new Text("Open Menu"),
                builder: (_, controller, child) =>
                {
                    return new ElevatedButton(onPressed: () => controller.Open(), child: child!);
                })));
        }

        // Test closeBehavior set to all.
        tester.PumpWidget(BuildDropdownMenu());

        // Tap the button to open the root anchor.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        // Tap the menu item to open the dropdown menu.
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<DropdownMenu<TestMenu>>());

        MenuAnchor dropdownMenuAnchor = tester.Widget<MenuAnchor>(Find.ByType<MenuAnchor>().Last);
        Assert.True(dropdownMenuAnchor.Controller!.IsOpen);

        // Tap the dropdown menu item.
        tester.Tap(FindMenuItemButton(TestMenu.MainMenu0.Label));
        tester.PumpAndSettle();
        // All menus should be closed.
        Finds.Nothing(Find.ByType<DropdownMenu<TestMenu>>());
        Finds.OneWidget(Find.ByType<MenuAnchor>());

        // Test closeBehavior set to self.
        tester.PumpWidget(BuildDropdownMenu(closeBehavior: DropdownMenuCloseBehavior.Self));

        // Tap the button to open the root anchor.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<DropdownMenu<TestMenu>>());

        // Tap the menu item to open the dropdown menu.
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        dropdownMenuAnchor = tester.Widget<MenuAnchor>(Find.ByType<MenuAnchor>().Last);
        Assert.True(dropdownMenuAnchor.Controller!.IsOpen);

        // Tap the menu item to open the dropdown menu.
        tester.Tap(FindMenuItemButton(TestMenu.MainMenu0.Label));
        tester.PumpAndSettle();
        // Only the dropdown menu should be closed.
        Assert.False(dropdownMenuAnchor.Controller!.IsOpen);

        // Test closeBehavior set to none.
        tester.PumpWidget(BuildDropdownMenu(closeBehavior: DropdownMenuCloseBehavior.None));

        // Tap the button to open the root anchor.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<DropdownMenu<TestMenu>>());

        // Tap the menu item to open the dropdown menu.
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        dropdownMenuAnchor = tester.Widget<MenuAnchor>(Find.ByType<MenuAnchor>().Last);
        Assert.True(dropdownMenuAnchor.Controller!.IsOpen);

        // Tap the dropdown menu item.
        tester.Tap(FindMenuItemButton(TestMenu.MainMenu0.Label));
        tester.PumpAndSettle();
        // None of the menus should be closed.
        Assert.True(dropdownMenuAnchor.Controller!.IsOpen);
    }

    private static readonly double TextFieldBottom = 56.0;

    [Fact(DisplayName = "when given loose constraints and expandedInsets is set")]
    public void WhenGivenLooseConstraintsAndExpandedInsetsIsSet()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            expandedInsets: EdgeInsets.Zero,
            initialSelection: TestMenu.MainMenu3,
            dropdownMenuEntries: MenuChildrenWithIcons))));

        // Open the menu.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        Assert.Equal(TextFieldBottom, tester.GetRect(FindMenuMaterial()).Top);
    }

    [Fact(DisplayName = "when given tight constraints and expandedInsets is set")]
    public void WhenGivenTightConstraintsAndExpandedInsetsIsSet()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            width: 200,
            height: 300,
            child: new DropdownMenu<TestMenu>(
                expandedInsets: EdgeInsets.Zero,
                initialSelection: TestMenu.MainMenu3,
                dropdownMenuEntries: MenuChildrenWithIcons)))));

        // Open the menu.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        Assert.Equal(TextFieldBottom, tester.GetRect(FindMenuMaterial()).Top);
    }

    // Regression test for https://github.com/flutter/flutter/issues/147076.
    [Fact(DisplayName = "when given loose constraints and expandedInsets is not set")]
    public void WhenGivenLooseConstraintsAndExpandedInsetsIsNotSet()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            initialSelection: TestMenu.MainMenu3,
            dropdownMenuEntries: MenuChildrenWithIcons))));

        // Open the menu.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        Assert.Equal(TextFieldBottom, tester.GetRect(FindMenuMaterial()).Top);
    }

    // Regression test for https://github.com/flutter/flutter/issues/147076.
    [Fact(DisplayName = "when given tight constraints and expandedInsets is not set")]
    public void WhenGivenTightConstraintsAndExpandedInsetsIsNotSet()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            width: 200,
            height: 300,
            child: new DropdownMenu<TestMenu>(
                initialSelection: TestMenu.MainMenu3,
                dropdownMenuEntries: MenuChildrenWithIcons)))));

        // Open the menu.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        Assert.Equal(TextFieldBottom, tester.GetRect(FindMenuMaterial()).Top);
    }

    // Regression test for https://github.com/flutter/flutter/issues/143505.
    [Theory(DisplayName = "Using keyboard navigation to select")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void UsingKeyboardNavigationToSelect(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        TestMenu? selectedMenu = null;
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(
            child: new DropdownMenu<TestMenu>(
            focusNode: focusNode,
            dropdownMenuEntries: MenuChildren,
            onSelected: menu =>
            {
                selectedMenu = menu;
            })))));

        // Adding FocusNode to IconButton causes the IconButton to receive focus.
        // Thus it does not matter if the TextField has a FocusNode or not.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();

        // Now the focus is on the icon button.
        Element iconButton = tester.FirstElement(Find.ByIcon(Icons.ArrowDropDown));
        Assert.True(Focus.Of(iconButton).HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();

        Assert.Equal(TestMenu.MainMenu0, selectedMenu);
    }

    // Regression test for https://github.com/flutter/flutter/issues/143505.
    [Theory(DisplayName = "Using keyboard navigation to select and without setting the FocusNode parameter")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void UsingKeyboardNavigationToSelectAndWithoutSettingTheFocusNodeParameter(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        TestMenu? selectedMenu = null;
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(
            child: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            onSelected: menu =>
            {
                selectedMenu = menu;
            })))));

        // Adding FocusNode to IconButton causes the IconButton to receive focus.
        // Thus it does not matter if the TextField has a FocusNode or not.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.Pump();

        // Now the focus is on the icon button.
        Element iconButton = tester.FirstElement(Find.ByIcon(Icons.ArrowDropDown));
        Assert.True(Focus.Of(iconButton).HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();

        Assert.Equal(TestMenu.MainMenu0, selectedMenu);
    }

    // Regression test for https://github.com/flutter/flutter/issues/177993.
    [Fact(DisplayName = "Pressing ESC key closes the menu when requestFocusOnTap is false")]
    public void PressingESCKeyClosesTheMenuWhenRequestFocusOnTapIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(
            child: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            requestFocusOnTap: false)))));

        // Move focus to the TextField and open the menu.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        Finds.OneWidget(FindMenuPanel());

        // Press ESC to close the menu.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.Nothing(FindMenuPanel());
    }

    [Fact(DisplayName = "Pressing ESC key closes the menu when requestFocusOnTap is true")]
    public void PressingESCKeyClosesTheMenuWhenRequestFocusOnTapIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(
            child: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            requestFocusOnTap: true)))));

        // Move focus to the TextField and open the menu.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        Finds.OneWidget(FindMenuPanel());

        // Press ESC to close the menu.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.Nothing(FindMenuPanel());
    }

    [Theory(DisplayName = "Pressing ESC key after changing the selected item closes the menu")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void PressingESCKeyAfterChangingTheSelectedItemClosesTheMenu(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: themeData,
            home: new Material.Material(child: new Center(child: new DropdownMenu<TestMenu>(
                dropdownMenuEntries: MenuChildren,
                initialSelection: MenuChildren[2].Value)))));

        // Move focus to the TextField and open the menu.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        Finds.OneWidget(FindMenuPanel());

        // Move the selection.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.True(IsItemHighlighted(tester, themeData, MenuChildren[3].Label));

        // Press ESC to close the menu.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.Pump();
        Finds.Nothing(FindMenuPanel());
    }

    [Fact(DisplayName = "DropdownMenu passes maxLines to TextField")]
    public void DropdownMenuPassesMaxLinesToTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(dropdownMenuEntries: MenuChildren))));
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        // Default behavior.
        Assert.Equal(1, textField.MaxLines);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            maxLines: null))));
        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Null(textField.MaxLines);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            maxLines: 2))));
        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(2, textField.MaxLines);
    }

    [Fact(DisplayName = "DropdownMenu passes textInputAction to TextField")]
    public void DropdownMenuPassesTextInputActionToTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(dropdownMenuEntries: MenuChildren))));
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        // Default behavior.
        Assert.Null(textField.TextInputAction);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            textInputAction: TextInputAction.Next))));
        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(TextInputAction.Next, textField.TextInputAction);
    }

    // Regression test for https://github.com/flutter/flutter/issues/162539
    [Fact(DisplayName = "When requestFocusOnTap is true, the TextField should gain focus after being tapped.")]
    public void WhenRequestFocusOnTapIsTrueTheTextFieldShouldGainFocusAfterBeingTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            requestFocusOnTap: true))));
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        Element textField = tester.FirstElement(Find.ByType<TextField>());
        Assert.True(Focus.Of(textField).HasFocus);
    }

    [Fact(DisplayName = "items can be constrained to be smaller than the text field with menuStyle")]
    public void ItemsCanBeConstrainedToBeSmallerThanTheTextFieldWithMenuStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        string longLabel = "This is a long text that it can overflow.";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<int?>(
            dropdownMenuEntries: [new DropdownMenuEntry<int?>(value: 0, label: longLabel)],
            menuStyle: new MenuStyle(maximumSize: new WidgetStatePropertyAll<Size?>(new Size(150.0, 50.0)))))));

        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
        Assert.Equal(150.0, tester.GetSize(FindMenuItemButton(longLabel)).Width);

        // The overwrite of menuStyle is different when a width is provided,
        // So it needs to be tested separately.
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            width: 200.0,
            dropdownMenuEntries: MenuChildren,
            menuStyle: new MenuStyle(maximumSize: new WidgetStatePropertyAll<Size?>(new Size(150.0, 50.0)))))));

        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
        Assert.Equal(150.0, tester.GetSize(FindMenuItemButton(MenuChildren.First().Label)).Width);

        // The overwrite of menuStyle is different when a width is provided but maximumSize is not,
        // So it needs to be tested separately.
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            width: 200.0,
            dropdownMenuEntries: MenuChildren,
            menuStyle: new MenuStyle()))));

        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        Assert.Equal(200.0, tester.GetSize(FindMenuItemButton(MenuChildren.First().Label)).Width);
    }

    [Fact(DisplayName =
        "ensure items are constrained to intrinsic size of DropdownMenu (width or anchor) when no maximumSize")]
    public void EnsureItemsAreConstrainedToIntrinsicSizeOfDropdownMenuWidthOrAnchorWhenNoMaximumSize()
    {
        using FrameworkDartTester tester = CreateTester();
        string shortLabel = "Male";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<int?>(
            width: 200,
            dropdownMenuEntries: [new DropdownMenuEntry<int?>(value: 0, label: shortLabel)],
            menuStyle: new MenuStyle()))));

        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        Assert.Equal(200.0, tester.GetSize(FindMenuItemButton(shortLabel)).Width);

        // Use expandedInsets to anchor the TextField to the same size as the parent.
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            width: double.PositiveInfinity,
            child: new DropdownMenu<int?>(
                expandedInsets: EdgeInsets.Symmetric(horizontal: 20),
                dropdownMenuEntries: [new DropdownMenuEntry<int?>(value: 0, label: shortLabel)],
                menuStyle: new MenuStyle())))));

        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
        // Default width is 800, so the expected width is 800 - padding (20 + 20).
        Assert.Equal(760.0, tester.GetSize(FindMenuItemButton(shortLabel)).Width);
    }

    // Regression test for https://github.com/flutter/flutter/issues/164905.
    [Fact(DisplayName = "ensure exclude semantics for trailing button")]
    public void EnsureExcludeSemanticsForTrailingButton()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<int?>(dropdownMenuEntries: [
            new DropdownMenuEntry<int?>(value: 0, label: "Item 0")
        ]))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    id: 1,
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(
                            id: 2,
                            children: [
                                new TestSemantics(
                                    id: 3,
                                    flags: SemanticsFlags.ScopesRoute,
                                    children: [
                                        ..(false ? (IEnumerable<TestSemantics>)[new TestSemantics(
                                            flags: SemanticsFlags.IsButton | SemanticsFlags.HasExpandedState,
                                            actions: SemanticsActions.Expand)] : [new TestSemantics(
                                            id: 5,
                                            inputType: SemanticsInputType.Text,
                                            flags: SemanticsFlags.IsTextField
                                            | SemanticsFlags.IsFocusable
                                            | SemanticsFlags.HasEnabledState
                                            | SemanticsFlags.IsEnabled
                                            | SemanticsFlags.IsReadOnly
                                            | SemanticsFlags.IsButton
                                            | SemanticsFlags.HasExpandedState,
                                            actions: SemanticsActions.Focus | SemanticsActions.Expand,
                                            textDirection: TextDirection.Ltr,
                                            currentValueLength: 0)])
                                    ])
                            ])
                    ])
            ]),
            ignoreRect: true,
            ignoreTransform: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "restorationId is passed to inner TextField")]
    public void RestorationIdIsPassedToInnerTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        string restorationId = "dropdown_menu";

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            requestFocusOnTap: true,
            restorationId: restorationId))));

        Finds.OneWidget(Find.ByType<TextField>());

        TextField textField = tester.FirstWidget<TextField>(Find.ByType<TextField>());
        Assert.Equal(restorationId, textField.RestorationId);
    }

    [Fact(DisplayName = "DropdownMenu does not include the default trailing icon when showTrailingIcon is false")]
    public void DropdownMenuDoesNotIncludeTheDefaultTrailingIconWhenShowTrailingIconIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            showTrailingIcon: false,
            dropdownMenuEntries: MenuChildren))));
        tester.Pump();

        Finder iconButton = Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown);
        Finds.Nothing(iconButton);
    }

    [Fact(DisplayName = "DropdownMenu does not include the provided trailing icon when showTrailingIcon is false")]
    public void DropdownMenuDoesNotIncludeTheProvidedTrailingIconWhenShowTrailingIconIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            trailingIcon: new Icon(Icons.AcUnit),
            showTrailingIcon: false,
            dropdownMenuEntries: MenuChildren))));
        tester.Pump();

        Finder iconButton = Find.WidgetWithIcon<IconButton>(Icons.AcUnit);
        Finds.Nothing(iconButton);
    }

    [Fact(DisplayName = "Explicitly provided controllers should not be disposed when switched out.")]
    public void ExplicitlyProvidedControllersShouldNotBeDisposedWhenSwitchedOut()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller1 = new TextEditingController();
        var controller2 = new TextEditingController();
        void PumpDropdownMenu(TextEditingController? controller)
        {
            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
                controller: controller,
                dropdownMenuEntries: MenuChildren))));
        }

        PumpDropdownMenu(controller1);
        PumpDropdownMenu(controller2);
        controller1.Dispose();
        controller2.Dispose();
        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/169942.
    [Fact(DisplayName = "DropdownMenu disabled state applies proper styling to label and selected value text")]
    public void DropdownMenuDisabledStateAppliesProperStylingToLabelAndSelectedValueText()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        Color disabledColor = themeData.ColorScheme.OnSurface.WithOpacity(0.38);

        Widget BuildDropdownMenu(bool isEnabled)
        {
            return new MaterialApp(
                theme: themeData,
                home: new Scaffold(body: new DropdownMenu<string>(
                    width: double.PositiveInfinity,
                    enabled: isEnabled,
                    initialSelection: "One",
                    label: new Text("Choose number"),
                    dropdownMenuEntries: [new DropdownMenuEntry<string>(value: "One", label: "One")])));
        }

        tester.PumpWidget(BuildDropdownMenu(isEnabled: true));

        // Find the TextField and its EditableText from DropdownMenu.
        TextField enabledTextField = tester.Widget<TextField>(Find.ByType<TextField>());
        EditableText enabledEditableText = tester.Widget<EditableText>(Find.ByType<EditableText>());

        // Verify enabled state styling for the TextField.
        Assert.True(enabledTextField.Enabled);
        Assert.NotEqual(disabledColor, enabledEditableText.Style.Color);

        // Switch to the disabled state by rebuilding the widget.
        tester.PumpWidget(BuildDropdownMenu(isEnabled: false));

        // Find the TextField and its EditableText in disabled state.
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        EditableText disabledEditableText = tester.Widget<EditableText>(Find.ByType<EditableText>());

        // Verify disabled state styling for the TextField.
        Assert.False(textField.Enabled);
        Assert.Equal(disabledColor, disabledEditableText.Style.Color);

        // Verify the selected value text has disabled color.
        EditableText selectedValueText = tester.Widget<EditableText>(Find.Descendant(
            of: Find.ByType<TextField>(),
            matching: Find.ByType<EditableText>()));
        Assert.Equal(disabledColor, selectedValueText.Style.Color);
    }

    [Fact(DisplayName = "DropdownMenu trailingIconFocusNode is created when not provided")]
    public void DropdownMenuTrailingIconFocusNodeIsCreatedWhenNotProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        var textFieldFocusNode = new FocusNode();
        var buttonFocusNode = new FocusNode();
        AddTearDown(() => textFieldFocusNode.Dispose());
        AddTearDown(() => buttonFocusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Column(children: [
            new DropdownMenu<TestMenu>(dropdownMenuEntries: MenuChildren, focusNode: textFieldFocusNode),
            new ElevatedButton(focusNode: buttonFocusNode, onPressed: () => { }, child: new Text("Button"))
        ]))));

        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();

        // Ensure the trailing icon does not have focus.
        // If FocusNode is not created then the TextField will have focus.
        Element iconButton = tester.FirstElement(Find.ByIcon(Icons.ArrowDropDown));
        Assert.True(Focus.Of(iconButton).HasFocus);

        // Ensure the TextField has focus.
        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();
        Assert.True(textFieldFocusNode.HasFocus);

        // Ensure the button has focus.
        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();
        Assert.True(buttonFocusNode.HasFocus);
    }

    [Fact(DisplayName = "DropdownMenu trailingIconFocusNode is used when provided")]
    public void DropdownMenuTrailingIconFocusNodeIsUsedWhenProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        var textFieldFocusNode = new FocusNode();
        var trailingIconFocusNode = new FocusNode();
        var buttonFocusNode = new FocusNode();
        AddTearDown(() => textFieldFocusNode.Dispose());
        AddTearDown(() => trailingIconFocusNode.Dispose());
        AddTearDown(() => buttonFocusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Column(children: [
            new DropdownMenu<TestMenu>(
                dropdownMenuEntries: MenuChildren,
                focusNode: textFieldFocusNode,
                trailingIconFocusNode: trailingIconFocusNode),
            new ElevatedButton(focusNode: buttonFocusNode, onPressed: () => { }, child: new Text("Button"))
        ]))));

        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();

        // Ensure the trailing icon has focus.
        Assert.True(trailingIconFocusNode.HasFocus);

        // Ensure the TextField has focus.
        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();
        Assert.True(textFieldFocusNode.HasFocus);

        // Ensure the button has focus.
        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();
        Assert.True(buttonFocusNode.HasFocus);
    }

    [DebugOnlyFact(DisplayName =
        "Throw assertion error when showTrailingIcon is false and trailingIconFocusNode is provided")]
    public void ThrowAssertionErrorWhenShowTrailingIconIsFalseAndTrailingIconFocusNodeIsProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            var focusNode = new FocusNode();
            AddTearDown(() => focusNode.Dispose());
            new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
                showTrailingIcon: false,
                trailingIconFocusNode: focusNode,
                dropdownMenuEntries: MenuChildren)));
        });
    }

    [Fact(DisplayName = "DropdownMenu can set cursorHeight")]
    public void DropdownMenuCanSetCursorHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        double cursorHeight = 4.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            cursorHeight: cursorHeight,
            dropdownMenuEntries: MenuChildren))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(cursorHeight, editableText.CursorHeight);
    }

    [Fact(DisplayName = "DropdownMenu.scrollPadding is passed through to EditableText")]
    public void DropdownMenuScrollPaddingIsPassedThroughToEditableText()
    {
        using FrameworkDartTester tester = CreateTester();
        var scrollPadding = EdgeInsets.All(30.0);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            scrollPadding: scrollPadding,
            dropdownMenuEntries: MenuChildren))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(scrollPadding, editableText.ScrollPadding);
    }

    [Fact(DisplayName = "DropdownMenu.scrollPadding defaults to EdgeInsets.all(20.0)")]
    public void DropdownMenuScrollPaddingDefaultsToEdgeInsetsAll200()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(dropdownMenuEntries: MenuChildren))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(EdgeInsets.All(20.0), editableText.ScrollPadding);
    }

    [Fact(DisplayName = "DropdownMenu accepts a MenuController")]
    public void DropdownMenuAcceptsAMenuController()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuController = new MenuController();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            menuController: menuController,
            dropdownMenuEntries: MenuChildren))));
        Finds.Nothing(FindMenuItemButton("Item 0").HitTestable());
        menuController.Open();
        tester.PumpAndSettle();
        Finds.OneWidget(FindMenuItemButton("Item 0").HitTestable());
        menuController.Close();
        tester.PumpAndSettle();
        Finds.Nothing(FindMenuItemButton("Item 0").HitTestable());
    }

    private static readonly string LabelText = "labelText";

    private static InputDecoration BuildDecorationWithSuffixIcon(BuildContext context, MenuController controller)
    {
        return new InputDecoration(
            labelText: LabelText,
            suffixIcon: controller.IsOpen ? new Icon(Icons.ArrowDropUp) : new Icon(Icons.ArrowDropDown));
    }

    private static InputDecoration BuildDecoration(BuildContext context, MenuController controller)
    {
        return new InputDecoration(labelText: LabelText);
    }

    [Fact(DisplayName = "Decoration properties set by decorationBuilder are applied")]
    public void DecorationPropertiesSetByDecorationBuilderAreApplied()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuController = new MenuController();
        var decoration = new InputDecoration(
            labelText: LabelText,
            helperText: "helperText",
            hintText: "hintText",
            filled: true);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            menuController: menuController,
            dropdownMenuEntries: MenuChildren,
            decorationBuilder: (_, _) =>
            {
                return decoration;
            }))));

        TextField textField = tester.FirstWidget<TextField>(Find.ByType<TextField>());
        InputDecoration effectiveDecoration = textField.Decoration!;

        Assert.Equal(decoration.LabelText, effectiveDecoration.LabelText);
        Assert.Equal(decoration.HelperText, effectiveDecoration.HelperText);
        Assert.Equal(decoration.HintText, effectiveDecoration.HintText);
        Assert.Equal(decoration.Filled, effectiveDecoration.Filled);
    }

    [Fact(DisplayName = "Custom decorationBuilder can replace default suffixIcon")]
    public void CustomDecorationBuilderCanReplaceDefaultSuffixIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuController = new MenuController();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            menuController: menuController,
            dropdownMenuEntries: MenuChildren,
            decorationBuilder: BuildDecorationWithSuffixIcon))));

        Finds.NWidgets(Find.ByIcon(Icons.ArrowDropDown), 2);
        Finds.Nothing(Find.ByType<IconButton>());
    }

    [Fact(DisplayName = "Default IconButton is used when decorationBuilder does not set InputDecoration.suffixIcon")]
    public void DefaultIconButtonIsUsedWhenDecorationBuilderDoesNotSetInputDecorationSuffixIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuController = new MenuController();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            menuController: menuController,
            dropdownMenuEntries: MenuChildren,
            decorationBuilder: BuildDecoration))));

        Finds.NWidgets(Find.ByType<IconButton>(), 2);
    }

    [DebugOnlyFact(DisplayName = "Passing label and decorationBuilder throws")]
    public void PassingLabelAndDecorationBuilderThrows()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuController = new MenuController();
        Assert.Throws<AssertionError>(() =>
        {
            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
                menuController: menuController,
                dropdownMenuEntries: MenuChildren,
                label: new Text("Label"),
                decorationBuilder: BuildDecoration))));
        });
    }

    [DebugOnlyFact(DisplayName = "Passing hintText and decorationBuilder throws")]
    public void PassingHintTextAndDecorationBuilderThrows()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuController = new MenuController();
        Assert.Throws<AssertionError>(() =>
        {
            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
                menuController: menuController,
                dropdownMenuEntries: MenuChildren,
                hintText: "hintText",
                decorationBuilder: BuildDecoration))));
        });
    }

    [DebugOnlyFact(DisplayName = "Passing helperText and decorationBuilder throws")]
    public void PassingHelperTextAndDecorationBuilderThrows()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuController = new MenuController();
        Assert.Throws<AssertionError>(() =>
        {
            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
                menuController: menuController,
                dropdownMenuEntries: MenuChildren,
                hintText: "hintText",
                decorationBuilder: BuildDecoration))));
        });
    }

    [DebugOnlyFact(DisplayName = "Passing errorText and decorationBuilder throws")]
    public void PassingErrorTextAndDecorationBuilderThrows()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuController = new MenuController();
        Assert.Throws<AssertionError>(() =>
        {
            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
                menuController: menuController,
                dropdownMenuEntries: MenuChildren,
                errorText: "errorText",
                decorationBuilder: BuildDecoration))));
        });
    }

    [Theory(DisplayName = "defaults to false on all platforms")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DefaultsToFalseOnAllPlatforms(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(dropdownMenuEntries: MenuChildren))));

        DropdownMenu<TestMenu> dropdownMenu = tester.FirstWidget<DropdownMenu<TestMenu>>(
            Find.ByType<DropdownMenu<TestMenu>>());
        Assert.False(dropdownMenu.SelectOnly);
    }

    [Fact(DisplayName = "when true and requestFocusOnTap is false, makes the text field readOnly")]
    public void WhenTrueAndRequestFocusOnTapIsFalseMakesTheTextFieldReadOnly()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            selectOnly: true,
            requestFocusOnTap: false))));

        TextField textField = tester.FirstWidget<TextField>(Find.ByType<TextField>());
        Assert.True(textField.ReadOnly);
    }

    [Fact(DisplayName = "when true and requestFocusOnTap is true, makes the text field readOnly")]
    public void WhenTrueAndRequestFocusOnTapIsTrueMakesTheTextFieldReadOnly()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            selectOnly: true,
            requestFocusOnTap: true))));

        TextField textField = tester.FirstWidget<TextField>(Find.ByType<TextField>());
        Assert.True(textField.ReadOnly);
    }

    [Fact(DisplayName = "when true and requestFocusOnTap is false, disables text field interactive selection")]
    public void WhenTrueAndRequestFocusOnTapIsFalseDisablesTextFieldInteractiveSelection()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            selectOnly: true,
            requestFocusOnTap: false))));

        TextField textField = tester.FirstWidget<TextField>(Find.ByType<TextField>());
        Assert.False(textField.EnableInteractiveSelection);
    }

    [Fact(DisplayName = "when true and requestFocusOnTap is true, disables text field interactive selection")]
    public void WhenTrueAndRequestFocusOnTapIsTrueDisablesTextFieldInteractiveSelection()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            selectOnly: true,
            requestFocusOnTap: true))));

        TextField textField = tester.FirstWidget<TextField>(Find.ByType<TextField>());
        Assert.False(textField.EnableInteractiveSelection);
    }

    [Fact(DisplayName = "when true and requestFocusOnTap is false, does not make the text field focusable")]
    public void WhenTrueAndRequestFocusOnTapIsFalseDoesNotMakeTheTextFieldFocusable()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            selectOnly: true,
            requestFocusOnTap: false))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.False(editableText.FocusNode.HasFocus);

        // Open the menu.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        Assert.False(editableText.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "when true and requestFocusOnTap is true, makes the text field focusable")]
    public void WhenTrueAndRequestFocusOnTapIsTrueMakesTheTextFieldFocusable()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            selectOnly: true,
            requestFocusOnTap: true))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.False(editableText.FocusNode.HasFocus);

        // Open the menu.
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        Assert.True(editableText.FocusNode.HasFocus);
    }

    [Fact(DisplayName = "when true and the text field is focused, pressing enter opens the menu")]
    public void WhenTrueAndTheTextFieldIsFocusedPressingEnterOpensTheMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuController = new MenuController();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenu<TestMenu>(
            menuController: menuController,
            focusNode: focusNode,
            dropdownMenuEntries: MenuChildren,
            selectOnly: true))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());

        // Focus the dropdownMenu.
        Assert.False(editableText.FocusNode.HasFocus);
        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(editableText.FocusNode.HasFocus);

        // Pressing enter opens the menu.
        Assert.False(menuController.IsOpen);
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        Assert.True(menuController.IsOpen);
    }

    [DebugOnlyFact(DisplayName = "when true, the mouse cursor should be SystemMouseCursors.click when hovered")]
    public void WhenTrueTheMouseCursorShouldBeSystemMouseCursorsClickWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildDropdownMenu() =>
            new MaterialApp(home: new Scaffold(body: new Column(children: [
                new DropdownMenu<TestMenu>(selectOnly: true, dropdownMenuEntries: MenuChildren)
            ])));

        tester.PumpWidget(BuildDropdownMenu());
        tester.PumpAndSettle();

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByType<TextField>()));
        Assert.Equal(
            SystemMouseCursors.Click,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    // Regression test for https://github.com/flutter/flutter/issues/174609.
    [Fact(DisplayName = "DropdownMenu keeps the selected item from filtered list after entries list is updated")]
    public void DropdownMenuKeepsTheSelectedItemFromFilteredListAfterEntriesListIsUpdated()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (_, setState) =>
        {
            return new DropdownMenu<TestMenu>(
                controller: controller,
                requestFocusOnTap: true,
                enableFilter: true,
                dropdownMenuEntries: MenuChildren.ToList(),
                onSelected: _ =>
                {
                    setState(() => { });
                });
        }))));

        // Open the menu.
        tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
        tester.Pump();

        // Filter the entries to only show 'Menu 1'.
        tester.EnterText(Find.ByType<TextField>().First, TestMenu.MainMenu1.Label);
        tester.Pump();

        // Select the 'Menu 1' item.
        tester.Tap(FindMenuItemButton(TestMenu.MainMenu1.Label));
        tester.PumpAndSettle();

        Assert.Equal(TestMenu.MainMenu1.Label, controller.Text);
    }

    [Fact(DisplayName = "DropdownMenu does not crash at zero area")]
    public void DropdownMenuDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new TextEditingController(text: "I");
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new DropdownMenu<TestMenu>(
            dropdownMenuEntries: MenuChildren,
            controller: controller)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DropdownMenu<TestMenu>>()));
        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();
        Finds.Widgets(Find.ByType<MenuItemButton>());
    }

    public static TheoryData<TextInputAction> FocusVariants() => [.. Enum.GetValues<TextInputAction>()];

    // Regression test for https://github.com/flutter/flutter/issues/177009.
    [Theory(DisplayName = "Handles focus correctly when TextInputAction is invoked")]
    [MemberData(nameof(FocusVariants))]
    public void HandlesFocusCorrectlyWhenTextInputActionIsInvoked(TextInputAction textInputAction)
    {
        using FrameworkDartTester tester = CreateTester();
        void EnsureCorrectFocusHandlingForAction(
            TextInputAction textInputAction,
            bool shouldLoseFocus,
            bool shouldFocusNext = false,
            bool shouldFocusPrevious = false)
        {
            var previousFocusNode = new FocusNode();
            var textFieldFocusNode = new FocusNode();
            var nextFocusNode = new FocusNode();
            AddTearDown(() => previousFocusNode.Dispose());
            AddTearDown(() => textFieldFocusNode.Dispose());
            AddTearDown(() => nextFocusNode.Dispose());

            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Column(children: [
                new TextButton(focusNode: previousFocusNode, child: new Text("Previous"), onPressed: () => { }),
                new DropdownMenu<TestMenu>(
                    dropdownMenuEntries: MenuChildren,
                    focusNode: textFieldFocusNode,
                    textInputAction: textInputAction,
                    requestFocusOnTap: true,
                    showTrailingIcon: false),
                new TextButton(focusNode: nextFocusNode, child: new Text("Next"), onPressed: () => { })
            ]))));

            Assert.False(textFieldFocusNode.HasFocus);

            // Tap on DropdownMenu to request focus on the TextField.
            tester.Tap(Find.ByType<DropdownMenu<TestMenu>>());
            tester.PumpAndSettle();
            Assert.True(textFieldFocusNode.HasFocus);

            tester.TestTextInput.ReceiveAction(textInputAction);
            tester.PumpAndSettle();

            Assert.Equal(shouldFocusPrevious, previousFocusNode.HasFocus);
            Assert.Equal(!shouldLoseFocus, textFieldFocusNode.HasFocus);
            Assert.Equal(shouldFocusNext, nextFocusNode.HasFocus);
        }

        // The expectations for each of the types of TextInputAction.
        var actionShouldLoseFocus = new Dictionary<TextInputAction, bool>
        {
            [TextInputAction.None] = false,
            [TextInputAction.Unspecified] = false,
            [TextInputAction.Done] = true,
            [TextInputAction.Go] = true,
            [TextInputAction.Search] = true,
            [TextInputAction.Send] = true,
            [TextInputAction.ContinueAction] = false,
            [TextInputAction.Join] = false,
            [TextInputAction.Route] = false,
            [TextInputAction.EmergencyCall] = false,
            [TextInputAction.Newline] = true,
            [TextInputAction.Next] = true,
            [TextInputAction.Previous] = true
        };

        Assert.True(actionShouldLoseFocus.ContainsKey(textInputAction));

        EnsureCorrectFocusHandlingForAction(
            textInputAction,
            shouldLoseFocus: actionShouldLoseFocus[textInputAction],
            shouldFocusNext: textInputAction == TextInputAction.Next,
            shouldFocusPrevious: textInputAction == TextInputAction.Previous);
    }

    // Regression test for https://github.com/flutter/flutter/issues/180121.
    [Fact(DisplayName = "Allow null entry to clear selection")]
    public void AllowNullEntryToClearSelection()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        string selectNoneLabel = "Select none";
        List<DropdownMenuEntry<string?>> nullableMenuItems = [
            new DropdownMenuEntry<string?>(value: null, label: selectNoneLabel),
            new DropdownMenuEntry<string?>(value: "a", label: "A"),
            new DropdownMenuEntry<string?>(value: "b", label: "B")
        ];

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (_, setState) =>
        {
            return new DropdownMenu<string?>(
                controller: controller,
                requestFocusOnTap: true,
                enableFilter: true,
                dropdownMenuEntries: nullableMenuItems,
                onSelected: _ =>
                {
                    setState(() => { });
                });
        }))));

        // Open the menu.
        tester.Tap(Find.ByType<DropdownMenu<string?>>());
        tester.Pump();

        // Select the 'None' item.
        tester.Tap(FindMenuItemButton(selectNoneLabel));
        tester.PumpAndSettle();

        Assert.Equal(selectNoneLabel, controller.Text);
    }

    private sealed class TestMenu(string name, string label)
    {
        public static readonly TestMenu MainMenu0 = new("mainMenu0", "Item 0");
        public static readonly TestMenu MainMenu1 = new("mainMenu1", "Menu 1");
        public static readonly TestMenu MainMenu2 = new("mainMenu2", "Item 2");
        public static readonly TestMenu MainMenu3 = new("mainMenu3", "Item 3");
        public static readonly TestMenu MainMenu4 = new("mainMenu4", "Item 4");
        public static readonly TestMenu MainMenu5 = new("mainMenu5", "Item 5");
        public static readonly TestMenu[] Values =
        [
            MainMenu0,
            MainMenu1,
            MainMenu2,
            MainMenu3,
            MainMenu4,
            MainMenu5,
        ];
        public string Label { get; } = label;
        public int Index => Array.IndexOf(Values, this);
        public override string ToString() => $"TestMenu.{name}";
    }

    private sealed class ShortMenu(string name, string label)
    {
        public static readonly ShortMenu Item0 = new("item0", "I0");
        public static readonly ShortMenu Item1 = new("item1", "I1");
        public static readonly ShortMenu Item2 = new("item2", "I2");
        public static readonly ShortMenu[] Values =
        [
            Item0,
            Item1,
            Item2,
        ];
        public string Label { get; } = label;
        public int Index => Array.IndexOf(Values, this);
        public override string ToString() => $"ShortMenu.{name}";
    }

    private sealed class TestDryLayout : SingleChildRenderObjectWidget
    {
        public TestDryLayout(Widget? child = null) : base(child: child)
        {
        }

        public override RenderObject CreateRenderObject(BuildContext context)
        {
            return new RenderTestDryLayout();
        }
    }

    private sealed class RenderTestDryLayout : RenderProxyBox
    {
        protected override void PerformLayout()
        {
            if (Child is null)
            {
                Size = Constraints.Smallest;
                return;
            }

            Child!.GetDryLayout(Constraints);
            Child!.Layout(Constraints, parentUsesSize: true);
            Size = Child!.Size;
        }
    }
}
