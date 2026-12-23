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

// Dart parity source: material_ui/test/bottom_navigation_bar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BottomNavigationBarUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "BottomNavigationBar callback test")]
    public void BottomNavigationBarCallbackTest()
    {
        using FrameworkDartTester tester = CreateTester();
        int mutatedIndex = default;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ],
            onTap: index =>
            {
                mutatedIndex = index;
            }))));

        tester.Tap(Find.Text("Alarm"));

        Assert.Equal(1, mutatedIndex);
    }

    [Fact(DisplayName = "Material2 - BottomNavigationBar content test")]
    public void Material2BottomNavigationBarContentTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        Assert.Equal(MaterialConstants.BottomNavigationBarHeight, box.Size.Height);
        Finds.OneWidget(Find.Text("AC"));
        Finds.OneWidget(Find.Text("Alarm"));
    }

    [Fact(DisplayName = "Material3 - BottomNavigationBar content test")]
    public void Material3BottomNavigationBarContentTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
            new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
            new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
        ]))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        // kBottomNavigationBarHeight is a minimum dimension.
        Assert.True(box.Size.Height >= MaterialConstants.BottomNavigationBarHeight);
        Finds.OneWidget(Find.Text("AC"));
        Finds.OneWidget(Find.Text("Alarm"));
    }

    [Fact(DisplayName = "Material2 - Fixed BottomNavigationBar defaults")]
    public void Material2FixedBottomNavigationBarDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xFF000001);
        var unselectedWidgetColor = new Color(0xFF000002);

        tester.PumpWidget(new MaterialApp(
            theme: (new ThemeData(useMaterial3: false) with
            {
                ColorScheme = ColorScheme.Light().CopyWith(primary: primaryColor),
                UnselectedWidgetColor = unselectedWidgetColor
            }),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Fixed,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        double selectedFontSize = 14.0;
        double unselectedFontSize = 12.0;
        TextStyle selectedFontStyle = tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!;
        TextStyle unselectedFontStyle = tester.RenderObject<RenderParagraph>(Find.Text("Alarm")).Text.Style!;
        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);
        Assert.Equal(primaryColor, selectedFontStyle.Color);
        Assert.Equal(selectedFontSize, selectedFontStyle.FontSize);
        Assert.Equal(FontWeight.W400, selectedFontStyle.FontWeight);
        Assert.Null(selectedFontStyle.Height);
        Assert.Equal(unselectedWidgetColor, unselectedFontStyle.Color);
        Assert.Equal(FontWeight.W400, unselectedFontStyle.FontWeight);
        Assert.Null(unselectedFontStyle.Height);
        // Unselected label has a font size of 14 but is scaled down to be font size 12.
        Assert.Equal(
            Matrix4.Diagonal3(Vector3.All(unselectedFontSize / selectedFontSize)),
            tester.FirstWidget<Transform>(Find.Ancestor(
                of: Find.Text("Alarm"),
                matching: Find.ByType<Transform>())).Matrix);
        Assert.Equal(primaryColor, selectedIcon.Color);
        Assert.Equal(24.0, selectedIcon.FontSize);
        Assert.Equal(unselectedWidgetColor, unselectedIcon.Color);
        Assert.Equal(24.0, unselectedIcon.FontSize);
        // There should not be any [Opacity] or [FadeTransition] widgets
        // since showUnselectedLabels and showSelectedLabels are true.
        Finder findOpacity = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<Opacity>());
        Finder findFadeTransition = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<FadeTransition>());
        Finds.Nothing(findOpacity);
        Finds.Nothing(findFadeTransition);
        Assert.Equal(8.0, GetMaterial(tester).Elevation);
    }

    [Fact(DisplayName = "Material3 - Fixed BottomNavigationBar defaults")]
    public void Material3FixedBottomNavigationBarDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xFF000001);
        var unselectedWidgetColor = new Color(0xFF000002);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                colorScheme: ColorScheme.Light().CopyWith(primary: primaryColor),
                unselectedWidgetColor: unselectedWidgetColor),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Fixed,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        double selectedFontSize = 14.0;
        double unselectedFontSize = 12.0;
        TextStyle selectedFontStyle = tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!;
        TextStyle unselectedFontStyle = tester.RenderObject<RenderParagraph>(Find.Text("Alarm")).Text.Style!;
        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);
        Assert.Equal(primaryColor, selectedFontStyle.Color);
        Assert.Equal(selectedFontSize, selectedFontStyle.FontSize);
        Assert.Equal(FontWeight.W400, selectedFontStyle.FontWeight);
        Assert.Equal(1.43, selectedFontStyle.Height);
        Assert.Equal(unselectedWidgetColor, unselectedFontStyle.Color);
        Assert.Equal(FontWeight.W400, unselectedFontStyle.FontWeight);
        Assert.Equal(1.43, unselectedFontStyle.Height);
        // Unselected label has a font size of 14 but is scaled down to be font size 12.
        Assert.Equal(
            Matrix4.Diagonal3(Vector3.All(unselectedFontSize / selectedFontSize)),
            tester.FirstWidget<Transform>(Find.Ancestor(
                of: Find.Text("Alarm"),
                matching: Find.ByType<Transform>())).Matrix);
        Assert.Equal(primaryColor, selectedIcon.Color);
        Assert.Equal(24.0, selectedIcon.FontSize);
        Assert.Equal(unselectedWidgetColor, unselectedIcon.Color);
        Assert.Equal(24.0, unselectedIcon.FontSize);
        // There should not be any [Opacity] or [FadeTransition] widgets
        // since showUnselectedLabels and showSelectedLabels are true.
        Finder findOpacity = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<Opacity>());
        Finder findFadeTransition = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<FadeTransition>());
        Finds.Nothing(findOpacity);
        Finds.Nothing(findFadeTransition);
        Assert.Equal(8.0, GetMaterial(tester).Elevation);
    }

    [Fact(DisplayName = "Custom selected and unselected font styles")]
    public void CustomSelectedAndUnselectedFontStyles()
    {
        using FrameworkDartTester tester = CreateTester();
        var selectedTextStyle = new TextStyle(FontWeight: FontWeight.W200, FontSize: 18.0);
        var unselectedTextStyle = new TextStyle(FontWeight: FontWeight.W600, FontSize: 12.0);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            selectedLabelStyle: selectedTextStyle,
            unselectedLabelStyle: unselectedTextStyle,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        TextStyle selectedFontStyle = tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!;
        TextStyle unselectedFontStyle = tester.RenderObject<RenderParagraph>(Find.Text("Alarm")).Text.Style!;
        Assert.Equal(selectedTextStyle.FontSize, selectedFontStyle.FontSize);
        Assert.Equal(selectedTextStyle.FontWeight, selectedFontStyle.FontWeight);
        Assert.Equal(
            Matrix4.Diagonal3(Vector3.All(unselectedTextStyle.FontSize!.Value / selectedTextStyle.FontSize!.Value)),
            tester.FirstWidget<Transform>(Find.Ancestor(
                of: Find.Text("Alarm"),
                matching: Find.ByType<Transform>())).Matrix);
        Assert.Equal(unselectedTextStyle.FontWeight, unselectedFontStyle.FontWeight);
    }

    [Fact(DisplayName = "font size on text styles overrides font size params")]
    public void FontSizeOnTextStylesOverridesFontSizeParams()
    {
        using FrameworkDartTester tester = CreateTester();
        var selectedTextStyle = new TextStyle(FontSize: 18.0);
        var unselectedTextStyle = new TextStyle(FontSize: 12.0);
        double selectedFontSize = 17.0;
        double unselectedFontSize = 11.0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            selectedLabelStyle: selectedTextStyle,
            unselectedLabelStyle: unselectedTextStyle,
            selectedFontSize: selectedFontSize,
            unselectedFontSize: unselectedFontSize,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        TextStyle selectedFontStyle = tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!;
        Assert.Equal(selectedTextStyle.FontSize, selectedFontStyle.FontSize);
        Assert.Equal(
            Matrix4.Diagonal3(Vector3.All(unselectedTextStyle.FontSize!.Value / selectedTextStyle.FontSize!.Value)),
            tester.FirstWidget<Transform>(Find.Ancestor(
                of: Find.Text("Alarm"),
                matching: Find.ByType<Transform>())).Matrix);
    }

    [Fact(DisplayName = "Custom selected and unselected icon themes")]
    public void CustomSelectedAndUnselectedIconThemes()
    {
        using FrameworkDartTester tester = CreateTester();
        var selectedIconTheme = new IconThemeData(Size: 36, Color: new Color(0x00000001));
        var unselectedIconTheme = new IconThemeData(Size: 18, Color: new Color(0x00000002));

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            selectedIconTheme: selectedIconTheme,
            unselectedIconTheme: unselectedIconTheme,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);
        Assert.Equal(selectedIconTheme.Color, selectedIcon.Color);
        Assert.Equal(selectedIconTheme.Size, selectedIcon.FontSize);
        Assert.Equal(unselectedIconTheme.Color, unselectedIcon.Color);
        Assert.Equal(unselectedIconTheme.Size, unselectedIcon.FontSize);
    }

    [Fact(DisplayName = "color on icon theme overrides selected and unselected item colors")]
    public void ColorOnIconThemeOverridesSelectedAndUnselectedItemColors()
    {
        using FrameworkDartTester tester = CreateTester();
        var selectedIconTheme = new IconThemeData(Size: 36, Color: new Color(0x00000001));
        var unselectedIconTheme = new IconThemeData(Size: 18, Color: new Color(0x00000002));
        var selectedItemColor = new Color(0x00000003);
        var unselectedItemColor = new Color(0x00000004);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            selectedIconTheme: selectedIconTheme,
            unselectedIconTheme: unselectedIconTheme,
            selectedItemColor: selectedItemColor,
            unselectedItemColor: unselectedItemColor,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        TextStyle selectedFontStyle = tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!;
        TextStyle unselectedFontStyle = tester.RenderObject<RenderParagraph>(Find.Text("Alarm")).Text.Style!;
        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);
        Assert.Equal(selectedIconTheme.Color, selectedIcon.Color);
        Assert.Equal(unselectedIconTheme.Color, unselectedIcon.Color);
        Assert.Equal(selectedItemColor, selectedFontStyle.Color);
        Assert.Equal(unselectedItemColor, unselectedFontStyle.Color);
    }

    [Fact(DisplayName = "Padding is calculated properly on items - all labels")]
    public void PaddingIsCalculatedProperlyOnItemsAllLabels()
    {
        using FrameworkDartTester tester = CreateTester();
        double selectedFontSize = 16.0;
        double selectedIconSize = 36.0;
        double unselectedIconSize = 20.0;
        var selectedIconTheme = new IconThemeData(Size: selectedIconSize);
        var unselectedIconTheme = new IconThemeData(Size: unselectedIconSize);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            showSelectedLabels: true,
            showUnselectedLabels: true,
            selectedFontSize: selectedFontSize,
            selectedIconTheme: selectedIconTheme,
            unselectedIconTheme: unselectedIconTheme,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        EdgeInsets selectedItemPadding = ItemPadding(tester, Icons.AcUnit);
        Assert.Equal(selectedFontSize / 2.0, selectedItemPadding.Top);
        Assert.Equal(selectedFontSize / 2.0, selectedItemPadding.Bottom);
        EdgeInsets unselectedItemPadding = ItemPadding(tester, Icons.AccessAlarm);
        double expectedUnselectedPadding = (selectedIconSize - unselectedIconSize) / 2.0 + selectedFontSize / 2.0;
        Assert.Equal(expectedUnselectedPadding, unselectedItemPadding.Top);
        Assert.Equal(expectedUnselectedPadding, unselectedItemPadding.Bottom);
    }

    [Fact(DisplayName = "Padding is calculated properly on items - selected labels only")]
    public void PaddingIsCalculatedProperlyOnItemsSelectedLabelsOnly()
    {
        using FrameworkDartTester tester = CreateTester();
        double selectedFontSize = 16.0;
        double selectedIconSize = 36.0;
        double unselectedIconSize = 20.0;
        var selectedIconTheme = new IconThemeData(Size: selectedIconSize);
        var unselectedIconTheme = new IconThemeData(Size: unselectedIconSize);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            showSelectedLabels: true,
            showUnselectedLabels: false,
            selectedFontSize: selectedFontSize,
            selectedIconTheme: selectedIconTheme,
            unselectedIconTheme: unselectedIconTheme,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        EdgeInsets selectedItemPadding = ItemPadding(tester, Icons.AcUnit);
        Assert.Equal(selectedFontSize / 2.0, selectedItemPadding.Top);
        Assert.Equal(selectedFontSize / 2.0, selectedItemPadding.Bottom);
        EdgeInsets unselectedItemPadding = ItemPadding(tester, Icons.AccessAlarm);
        Assert.Equal((selectedIconSize - unselectedIconSize) / 2.0 + selectedFontSize, unselectedItemPadding.Top);
        Assert.Equal((selectedIconSize - unselectedIconSize) / 2.0, unselectedItemPadding.Bottom);
    }

    [Fact(DisplayName = "Padding is calculated properly on items - no labels")]
    public void PaddingIsCalculatedProperlyOnItemsNoLabels()
    {
        using FrameworkDartTester tester = CreateTester();
        double selectedFontSize = 16.0;
        double selectedIconSize = 36.0;
        double unselectedIconSize = 20.0;
        var selectedIconTheme = new IconThemeData(Size: selectedIconSize);
        var unselectedIconTheme = new IconThemeData(Size: unselectedIconSize);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            showSelectedLabels: false,
            showUnselectedLabels: false,
            selectedFontSize: selectedFontSize,
            selectedIconTheme: selectedIconTheme,
            unselectedIconTheme: unselectedIconTheme,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        EdgeInsets selectedItemPadding = ItemPadding(tester, Icons.AcUnit);
        Assert.Equal(selectedFontSize, selectedItemPadding.Top);
        Assert.Equal(0.0, selectedItemPadding.Bottom);
        EdgeInsets unselectedItemPadding = ItemPadding(tester, Icons.AccessAlarm);
        Assert.Equal((selectedIconSize - unselectedIconSize) / 2.0 + selectedFontSize, unselectedItemPadding.Top);
        Assert.Equal((selectedIconSize - unselectedIconSize) / 2.0, unselectedItemPadding.Bottom);
    }

    [Fact(DisplayName = "Material2 - Shifting BottomNavigationBar defaults")]
    public void Material2ShiftingBottomNavigationBarDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Shifting,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        double selectedFontSize = 14.0;
        Assert.Equal(selectedFontSize, tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!.FontSize);
        Assert.Equal(MaterialColors.White, tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!.Color);
        Assert.Equal(0.0, GetOpacity(tester, "Alarm"));
        Assert.Equal(8.0, GetMaterial(tester).Elevation);
    }

    [Fact(DisplayName = "Material3 - Shifting BottomNavigationBar defaults")]
    public void Material3ShiftingBottomNavigationBarDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Shifting,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        double selectedFontSize = 14.0;
        Assert.Equal(selectedFontSize, tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!.FontSize);
        ThemeData theme = Theme.Of(tester.Element(Find.Text("AC")));
        Assert.Equal(
            theme.ColorScheme.Surface,
            tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!.Color);
        Assert.Equal(0.0, GetOpacity(tester, "Alarm"));
        Assert.Equal(8.0, GetMaterial(tester).Elevation);
    }

    [Fact(DisplayName = "Fixed BottomNavigationBar custom font size, color")]
    public void FixedBottomNavigationBarCustomFontSizeColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xFF000000);
        var unselectedWidgetColor = new Color(0xFFD501FF);
        var selectedColor = new Color(0xFF0004FF);
        var unselectedColor = new Color(0xFFE5FF00);
        double selectedFontSize = 18.0;
        double unselectedFontSize = 14.0;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryColor: primaryColor, unselectedWidgetColor: unselectedWidgetColor),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Fixed,
                selectedFontSize: selectedFontSize,
                unselectedFontSize: unselectedFontSize,
                selectedItemColor: selectedColor,
                unselectedItemColor: unselectedColor,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);

        Assert.Equal(selectedFontSize, tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!.FontSize);
        // Unselected label has a font size of 18 but is scaled down to be font size 14.
        Assert.Equal(selectedFontSize, tester.RenderObject<RenderParagraph>(Find.Text("Alarm")).Text.Style!.FontSize);
        Assert.Equal(
            Matrix4.Diagonal3(Vector3.All(unselectedFontSize / selectedFontSize)),
            tester.FirstWidget<Transform>(Find.Ancestor(
                of: Find.Text("Alarm"),
                matching: Find.ByType<Transform>())).Matrix);
        Assert.Equal(selectedColor, tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!.Color);
        Assert.Equal(unselectedColor, tester.RenderObject<RenderParagraph>(Find.Text("Alarm")).Text.Style!.Color);
        Assert.Equal(selectedColor, selectedIcon.Color);
        Assert.Equal(unselectedColor, unselectedIcon.Color);
        // There should not be any [Opacity] or [FadeTransition] widgets
        // since showUnselectedLabels and showSelectedLabels are true.
        Finder findOpacity = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<Opacity>());
        Finder findFadeTransition = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<FadeTransition>());
        Finds.Nothing(findOpacity);
        Finds.Nothing(findFadeTransition);
    }

    [Fact(DisplayName = "Shifting BottomNavigationBar custom font size, color")]
    public void ShiftingBottomNavigationBarCustomFontSizeColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xFF000000);
        var unselectedWidgetColor = new Color(0xFFD501FF);
        var selectedColor = new Color(0xFF0004FF);
        var unselectedColor = new Color(0xFFE5FF00);
        double selectedFontSize = 18.0;
        double unselectedFontSize = 14.0;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryColor: primaryColor, unselectedWidgetColor: unselectedWidgetColor),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Shifting,
                selectedFontSize: selectedFontSize,
                unselectedFontSize: unselectedFontSize,
                selectedItemColor: selectedColor,
                unselectedItemColor: unselectedColor,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);

        Assert.Equal(selectedFontSize, tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!.FontSize);
        Assert.Equal(selectedColor, tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!.Color);
        Assert.Equal(0.0, GetOpacity(tester, "Alarm"));

        Assert.Equal(selectedColor, selectedIcon.Color);
        Assert.Equal(unselectedColor, unselectedIcon.Color);
    }

    [Fact(DisplayName =
        "label style color should override itemColor only for the label for BottomNavigationBarType.fixed")]
    public void LabelStyleColorShouldOverrideItemColorOnlyForTheLabelForBottomNavigationBarTypeFixed()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xFF000000);
        var unselectedWidgetColor = new Color(0xFFD501FF);
        var selectedColor = new Color(0xFF0004FF);
        var unselectedColor = new Color(0xFFE5FF00);
        var selectedLabelColor = new Color(0xFFFF9900);
        var unselectedLabelColor = new Color(0xFF92F74E);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryColor: primaryColor, unselectedWidgetColor: unselectedWidgetColor),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Fixed,
                selectedLabelStyle: new TextStyle(Color: selectedLabelColor),
                unselectedLabelStyle: new TextStyle(Color: unselectedLabelColor),
                selectedItemColor: selectedColor,
                unselectedItemColor: unselectedColor,
                useLegacyColorScheme: false,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);

        Assert.Equal(selectedColor, selectedIcon.Color);
        Assert.Equal(unselectedColor, unselectedIcon.Color);
        Assert.Equal(selectedLabelColor, tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!.Color);
        Assert.Equal(
            unselectedLabelColor,
            tester.RenderObject<RenderParagraph>(Find.Text("Alarm")).Text.Style!.Color);
    }

    [Fact(DisplayName =
        "label style color should override itemColor only for the label for BottomNavigationBarType.shifting")]
    public void LabelStyleColorShouldOverrideItemColorOnlyForTheLabelForBottomNavigationBarTypeShifting()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xFF000000);
        var unselectedWidgetColor = new Color(0xFFD501FF);
        var selectedColor = new Color(0xFF0004FF);
        var unselectedColor = new Color(0xFFE5FF00);
        var selectedLabelColor = new Color(0xFFFF9900);
        var unselectedLabelColor = new Color(0xFF92F74E);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryColor: primaryColor, unselectedWidgetColor: unselectedWidgetColor),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Shifting,
                selectedLabelStyle: new TextStyle(Color: selectedLabelColor),
                unselectedLabelStyle: new TextStyle(Color: unselectedLabelColor),
                selectedItemColor: selectedColor,
                unselectedItemColor: unselectedColor,
                useLegacyColorScheme: false,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);

        Assert.Equal(selectedColor, selectedIcon.Color);
        Assert.Equal(unselectedColor, unselectedIcon.Color);
        Assert.Equal(selectedLabelColor, tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!.Color);
        Assert.Equal(
            unselectedLabelColor,
            tester.RenderObject<RenderParagraph>(Find.Text("Alarm")).Text.Style!.Color);
    }

    [Fact(DisplayName = "iconTheme color should override itemColor for BottomNavigationBarType.fixed")]
    public void IconThemeColorShouldOverrideItemColorForBottomNavigationBarTypeFixed()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xFF000000);
        var unselectedWidgetColor = new Color(0xFFD501FF);
        var selectedColor = new Color(0xFF0004FF);
        var unselectedColor = new Color(0xFFE5FF00);
        var selectedLabelColor = new Color(0xFFFF9900);
        var unselectedLabelColor = new Color(0xFF92F74E);
        var selectedIconThemeColor = new Color(0xFF1E7723);
        var unselectedIconThemeColor = new Color(0xFF009688);
        var selectedIconTheme = new IconThemeData(Size: 20, Color: selectedIconThemeColor);
        var unselectedIconTheme = new IconThemeData(Size: 18, Color: unselectedIconThemeColor);
        var selectedTextStyle = new TextStyle(FontSize: 18.0, Color: selectedLabelColor);
        var unselectedTextStyle = new TextStyle(FontSize: 18.0, Color: unselectedLabelColor);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryColor: primaryColor, unselectedWidgetColor: unselectedWidgetColor),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Fixed,
                selectedLabelStyle: selectedTextStyle,
                unselectedLabelStyle: unselectedTextStyle,
                selectedIconTheme: selectedIconTheme,
                unselectedIconTheme: unselectedIconTheme,
                selectedItemColor: selectedColor,
                unselectedItemColor: unselectedColor,
                useLegacyColorScheme: false,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);

        Assert.Equal(selectedIconThemeColor, selectedIcon.Color);
        Assert.Equal(unselectedIconThemeColor, unselectedIcon.Color);
    }

    [Fact(DisplayName = "iconTheme color should override itemColor for BottomNavigationBarType.shifted")]
    public void IconThemeColorShouldOverrideItemColorForBottomNavigationBarTypeShifted()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xFF000000);
        var unselectedWidgetColor = new Color(0xFFD501FF);
        var selectedLabelColor = new Color(0xFFFF9900);
        var unselectedLabelColor = new Color(0xFF92F74E);
        var selectedIconThemeColor = new Color(0xFF1E7723);
        var unselectedIconThemeColor = new Color(0xFF009688);
        var selectedIconTheme = new IconThemeData(Size: 20, Color: selectedIconThemeColor);
        var unselectedIconTheme = new IconThemeData(Size: 18, Color: unselectedIconThemeColor);
        var selectedTextStyle = new TextStyle(FontSize: 18.0, Color: selectedLabelColor);
        var unselectedTextStyle = new TextStyle(FontSize: 18.0, Color: unselectedLabelColor);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryColor: primaryColor, unselectedWidgetColor: unselectedWidgetColor),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Shifting,
                selectedLabelStyle: selectedTextStyle,
                unselectedLabelStyle: unselectedTextStyle,
                selectedIconTheme: selectedIconTheme,
                unselectedIconTheme: unselectedIconTheme,
                useLegacyColorScheme: false,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);

        Assert.Equal(selectedIconThemeColor, selectedIcon.Color);
        Assert.Equal(unselectedIconThemeColor, unselectedIcon.Color);
    }

    [Fact(DisplayName = "iconTheme color should override itemColor color for BottomNavigationBarType.fixed")]
    public void IconThemeColorShouldOverrideItemColorColorForBottomNavigationBarTypeFixed()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xFF000000);
        var unselectedWidgetColor = new Color(0xFFD501FF);
        var selectedIconThemeColor = new Color(0xFF1E7723);
        var unselectedIconThemeColor = new Color(0xFF009688);
        var selectedIconTheme = new IconThemeData(Size: 20, Color: selectedIconThemeColor);
        var unselectedIconTheme = new IconThemeData(Size: 18, Color: unselectedIconThemeColor);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryColor: primaryColor, unselectedWidgetColor: unselectedWidgetColor),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Fixed,
                selectedIconTheme: selectedIconTheme,
                unselectedIconTheme: unselectedIconTheme,
                useLegacyColorScheme: false,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);

        Assert.Equal(selectedIconThemeColor, selectedIcon.Color);
        Assert.Equal(unselectedIconThemeColor, unselectedIcon.Color);
    }

    [Fact(DisplayName = "iconTheme color should override itemColor for BottomNavigationBarType.shifted")]
    public void IconThemeColorShouldOverrideItemColorForBottomNavigationBarTypeShifted2()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xFF000000);
        var unselectedWidgetColor = new Color(0xFFD501FF);
        var selectedColor = new Color(0xFF0004FF);
        var unselectedColor = new Color(0xFFE5FF00);
        var selectedIconThemeColor = new Color(0xFF1E7723);
        var unselectedIconThemeColor = new Color(0xFF009688);
        var selectedIconTheme = new IconThemeData(Size: 20, Color: selectedIconThemeColor);
        var unselectedIconTheme = new IconThemeData(Size: 18, Color: unselectedIconThemeColor);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(primaryColor: primaryColor, unselectedWidgetColor: unselectedWidgetColor),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Shifting,
                selectedIconTheme: selectedIconTheme,
                unselectedIconTheme: unselectedIconTheme,
                selectedItemColor: selectedColor,
                unselectedItemColor: unselectedColor,
                useLegacyColorScheme: false,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);

        Assert.Equal(selectedIconThemeColor, selectedIcon.Color);
        Assert.Equal(unselectedIconThemeColor, unselectedIcon.Color);
    }

    [Fact(DisplayName = "Fixed BottomNavigationBar can hide unselected labels")]
    public void FixedBottomNavigationBarCanHideUnselectedLabels()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            showUnselectedLabels: false,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        Assert.Equal(1.0, GetOpacity(tester, "AC"));
        Assert.Equal(0.0, GetOpacity(tester, "Alarm"));
    }

    [Fact(DisplayName = "Fixed BottomNavigationBar can update background color")]
    public void FixedBottomNavigationBarCanUpdateBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color color = MaterialColors.Yellow;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            backgroundColor: color,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        Assert.Equal(color, GetMaterial(tester).Color);
    }

    [Fact(DisplayName = "Shifting BottomNavigationBar background color is overridden by item color")]
    public void ShiftingBottomNavigationBarBackgroundColorIsOverriddenByItemColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color itemColor = MaterialColors.Yellow;
        Color backgroundColor = MaterialColors.Blue;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Shifting,
            backgroundColor: backgroundColor,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC", backgroundColor: itemColor),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        Assert.Equal(itemColor, GetMaterial(tester).Color);
    }

    [DebugOnlyFact(DisplayName = "Specifying both selectedItemColor and fixedColor asserts")]
    public void SpecifyingBothSelectedItemColorAndFixedColorAsserts()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            return new BottomNavigationBar(
                selectedItemColor: MaterialColors.Black,
                fixedColor: MaterialColors.Black,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]);
        });
    }

    [Fact(DisplayName = "Fixed BottomNavigationBar uses fixedColor when selectedItemColor not provided")]
    public void FixedBottomNavigationBarUsesFixedColorWhenSelectedItemColorNotProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Color fixedColor = MaterialColors.Black;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            fixedColor: fixedColor,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        Assert.Equal(fixedColor, tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!.Color);
    }

    [Fact(DisplayName = "setting selectedFontSize to zero hides all labels")]
    public void SettingSelectedFontSizeToZeroHidesAllLabels()
    {
        using FrameworkDartTester tester = CreateTester();
        double customElevation = 3.0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            elevation: customElevation,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        Assert.Equal(customElevation, GetMaterial(tester).Elevation);
    }

    [Fact(DisplayName = "Material2 - BottomNavigationBar adds bottom padding to height")]
    public void Material2BottomNavigationBarAddsBottomPaddingToHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new MediaQuery(
                data: new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: 40.0)),
                child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ])))));

        double expectedHeight = MaterialConstants.BottomNavigationBarHeight + 40.0;
        Assert.Equal(expectedHeight, tester.GetSize(Find.ByType<BottomNavigationBar>()).Height);
    }

    [Fact(DisplayName = "Material3 - BottomNavigationBar adds bottom padding to height")]
    public void Material3BottomNavigationBarAddsBottomPaddingToHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: 40.0)),
            child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ])))));

        double expectedMinHeight = MaterialConstants.BottomNavigationBarHeight + 40.0;
        Assert.True(tester.GetSize(Find.ByType<BottomNavigationBar>()).Height >= expectedMinHeight);
    }

    [Fact(DisplayName = "BottomNavigationBar adds bottom padding to height with a custom font size")]
    public void BottomNavigationBarAddsBottomPaddingToHeightWithACustomFontSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(ViewPadding: EdgeInsets.Only(bottom: 40.0)),
            child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                selectedFontSize: 8,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ])))));

        double expectedHeight = MaterialConstants.BottomNavigationBarHeight + 40.0;
        Assert.Equal(expectedHeight, tester.GetSize(Find.ByType<BottomNavigationBar>()).Height);
    }

    [Fact(DisplayName = "BottomNavigationBar height will not change when toggle keyboard")]
    public void BottomNavigationBarHeightWillNotChangeWhenToggleKeyboard()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            selectedFontSize: 8,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]));

        // Test the bar height is correct when not showing the keyboard.
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: 40.0),
                Padding: EdgeInsets.Only(bottom: 40.0)),
            child: child)));

        // Expect the height is the correct.
        double expectedHeight = MaterialConstants.BottomNavigationBarHeight + 40.0;
        Assert.Equal(expectedHeight, tester.GetSize(Find.ByType<BottomNavigationBar>()).Height);

        // Now we show the keyboard.
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(
                ViewPadding: EdgeInsets.Only(bottom: 40.0),
                ViewInsets: EdgeInsets.Only(bottom: 336.0)),
            child: child)));

        // Expect the height is the same.
        Assert.Equal(expectedHeight, tester.GetSize(Find.ByType<BottomNavigationBar>()).Height);
    }

    [Fact(DisplayName = "BottomNavigationBar action size test")]
    public void BottomNavigationBarActionSizeTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Shifting,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        IEnumerable<RenderBox> actions = tester.RenderObjectList<RenderBox>(Find.ByType<InkResponse>());
        Assert.Equal(2, actions.Count());
        Assert.Equal(480.0, actions.ElementAt(0).Size.Width);
        Assert.Equal(320.0, actions.ElementAt(1).Size.Width);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            currentIndex: 1,
            type: BottomNavigationBarType.Shifting,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        tester.Pump(Ms(200));

        actions = tester.RenderObjectList<RenderBox>(Find.ByType<InkResponse>());
        Assert.Equal(2, actions.Count());
        Assert.Equal(320.0, actions.ElementAt(0).Size.Width);
        Assert.Equal(480.0, actions.ElementAt(1).Size.Width);
    }

    [Fact(DisplayName = "BottomNavigationBar multiple taps test")]
    public void BottomNavigationBarMultipleTapsTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Shifting,
            items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessTime), label: "Time"),
                new BottomNavigationBarItem(icon: new Icon(Icons.Add), label: "Add")
            ]))));

        // We want to make sure that the last label does not get displaced,
        // irrespective of how many taps happen on the first N - 1 labels and how
        // they grow.
        IEnumerable<RenderBox> actions = tester.RenderObjectList<RenderBox>(Find.ByType<InkResponse>());
        Offset originalOrigin = actions.ElementAt(3).LocalToGlobal(Offset.Zero);

        tester.Tap(Find.Text("AC"));
        tester.Pump();
        tester.Pump(Ms(100));

        actions = tester.RenderObjectList<RenderBox>(Find.ByType<InkResponse>());
        Assert.Equal(originalOrigin, actions.ElementAt(3).LocalToGlobal(Offset.Zero));

        tester.Tap(Find.Text("Alarm"));
        tester.Pump();
        tester.Pump(Ms(100));

        actions = tester.RenderObjectList<RenderBox>(Find.ByType<InkResponse>());
        Assert.Equal(originalOrigin, actions.ElementAt(3).LocalToGlobal(Offset.Zero));

        tester.Tap(Find.Text("Time"));
        tester.Pump();
        tester.Pump(Ms(100));

        actions = tester.RenderObjectList<RenderBox>(Find.ByType<InkResponse>());
        Assert.Equal(originalOrigin, actions.ElementAt(3).LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "BottomNavigationBar inherits shadowed app theme for shifting navbar")]
    public void BottomNavigationBarInheritsShadowedAppThemeForShiftingNavbar()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            home: new Theme(
                data: new ThemeData(brightness: Brightness.Dark),
                child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                    type: BottomNavigationBarType.Shifting,
                    items: [
                        new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                        new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm"),
                        new BottomNavigationBarItem(icon: new Icon(Icons.AccessTime), label: "Time"),
                        new BottomNavigationBarItem(icon: new Icon(Icons.Add), label: "Add")
                    ])))));

        tester.Tap(Find.Text("Alarm"));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(Brightness.Dark, Theme.Of(tester.Element(Find.Text("Alarm"))).Brightness);
    }

    [Fact(DisplayName = "BottomNavigationBar inherits shadowed app theme for fixed navbar")]
    public void BottomNavigationBarInheritsShadowedAppThemeForFixedNavbar()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Light),
            home: new Theme(
                data: new ThemeData(brightness: Brightness.Dark),
                child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                    type: BottomNavigationBarType.Fixed,
                    items: [
                        new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                        new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm"),
                        new BottomNavigationBarItem(icon: new Icon(Icons.AccessTime), label: "Time"),
                        new BottomNavigationBarItem(icon: new Icon(Icons.Add), label: "Add")
                    ])))));

        tester.Tap(Find.Text("Alarm"));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(Brightness.Dark, Theme.Of(tester.Element(Find.Text("Alarm"))).Brightness);
    }

    [Fact(DisplayName = "BottomNavigationBar iconSize test")]
    public void BottomNavigationBarIconSizeTest()
    {
        using FrameworkDartTester tester = CreateTester();
        double builderIconSize = default;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            iconSize: 12.0,
            items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(
                    label: "B",
                    icon: new Builder(builder: context =>
                    {
                        builderIconSize = IconTheme.Of(context).Size!.Value;
                        return new SizedBox(width: builderIconSize, height: builderIconSize);
                    }))
            ]))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(12.0, box.Size.Width);
        Assert.Equal(12.0, box.Size.Height);
        Assert.Equal(12.0, builderIconSize);
    }

    [Fact(DisplayName = "Material2 - BottomNavigationBar responds to textScaleFactor")]
    public void Material2BottomNavigationBarRespondsToTextScaleFactor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Fixed,
                items: [
                    new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                    new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
                ]))));
        RenderBox defaultBox = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        Assert.Equal(MaterialConstants.BottomNavigationBarHeight, defaultBox.Size.Height);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Shifting,
            items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ]))));
        RenderBox shiftingBox = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        Assert.Equal(MaterialConstants.BottomNavigationBarHeight, shiftingBox.Size.Height);
        tester.PumpWidget(new MaterialApp(home: MediaQuery.WithClampedTextScaling(
            minScaleFactor: 2.0,
            maxScaleFactor: 2.0,
            child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        Assert.Equal(56.0, box.Size.Height);
    }

    [Fact(DisplayName = "Material3 - BottomNavigationBar responds to textScaleFactor")]
    public void Material3BottomNavigationBarRespondsToTextScaleFactor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ]))));
        RenderBox defaultBox = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        // kBottomNavigationBarHeight is a minimum dimension.
        Assert.True(defaultBox.Size.Height >= MaterialConstants.BottomNavigationBarHeight);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Shifting,
            items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ]))));
        RenderBox shiftingBox = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        // kBottomNavigationBarHeight is a minimum dimension.
        Assert.True(shiftingBox.Size.Height >= MaterialConstants.BottomNavigationBarHeight);

        tester.PumpWidget(new MaterialApp(home: MediaQuery.WithClampedTextScaling(
            minScaleFactor: 2.0,
            maxScaleFactor: 2.0,
            child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        // kBottomNavigationBarHeight is a minimum dimension.
        Assert.True(box.Size.Height >= MaterialConstants.BottomNavigationBarHeight);
    }

    [Fact(DisplayName = "Material2 - BottomNavigationBar does not grow with textScaleFactor when labels are provided")]
    public void Material2BottomNavigationBarDoesNotGrowWithTextScaleFactorWhenLabelsAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Fixed,
                items: [
                    new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                    new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
                ]))));

        RenderBox defaultBox = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        Assert.Equal(MaterialConstants.BottomNavigationBarHeight, defaultBox.Size.Height);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Shifting,
            items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ]))));

        RenderBox shiftingBox = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        Assert.Equal(MaterialConstants.BottomNavigationBarHeight, shiftingBox.Size.Height);

        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(TextScaler: TextScaler.Linear(2.0)),
            child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        Assert.Equal(MaterialConstants.BottomNavigationBarHeight, box.Size.Height);
    }

    [Fact(DisplayName = "Material3 - BottomNavigationBar does not grow with textScaleFactor when labels are provided")]
    public void Material3BottomNavigationBarDoesNotGrowWithTextScaleFactorWhenLabelsAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Fixed,
            items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ]))));

        RenderBox defaultBox = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        // kBottomNavigationBarHeight is a minimum dimension.
        Assert.True(defaultBox.Size.Height >= MaterialConstants.BottomNavigationBarHeight);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
            type: BottomNavigationBarType.Shifting,
            items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ]))));

        RenderBox shiftingBox = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        // kBottomNavigationBarHeight is a minimum dimension.
        Assert.True(shiftingBox.Size.Height >= MaterialConstants.BottomNavigationBarHeight);

        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(TextScaler: TextScaler.Linear(2.0)),
            child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        Assert.Equal(defaultBox.Size.Height, box.Size.Height);
        Assert.Equal(shiftingBox.Size.Height, box.Size.Height);
    }

    [Fact(DisplayName =
        "Material2 - BottomNavigationBar shows tool tips with text scaling on long press when labels are provided")]
    public void Material2BottomNavigationBarShowsToolTipsWithTextScalingOnLongPressWhenLabelsAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        string label = "Foo";

        Widget BuildApp(double textScaleFactor)
        {
            return MediaQuery.WithClampedTextScaling(
                minScaleFactor: textScaleFactor,
                maxScaleFactor: textScaleFactor,
                child: new Localizations(
                    locale: new Locale("en", "US"),
                    delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Navigator(onGenerateRoute: _ =>
                        {
                            return new MaterialPageRoute<object?>(builder: _ =>
                            {
                                return new MaterialApp(
                                    theme: new ThemeData(useMaterial3: false),
                                    home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                                        new BottomNavigationBarItem(
                                            label: label,
                                            icon: new Icon(Icons.AcUnit),
                                            tooltip: label),
                                        new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
                                    ])));
                            });
                        }))));
        }

        tester.PumpWidget(BuildApp(textScaleFactor: 1.0));
        Finds.OneWidget(Find.Text(label));
        tester.LongPress(Find.Text(label));
        Finds.NWidgets(Find.Text(label), 2);
        Assert.Equal(new Size(42.0, 14.0), tester.GetSize(Find.Text(label).Last));
        tester.PumpAndSettle(TimeSpan.FromSeconds(2));

        tester.PumpWidget(BuildApp(textScaleFactor: 4.0));
        Finds.OneWidget(Find.Text(label));
        tester.LongPress(Find.Text(label));
        Assert.Equal(new Size(168.0, 56.0), tester.GetSize(Find.Text(label).Last));
    }

    [Fact(DisplayName =
        "Material3 - BottomNavigationBar shows tool tips with text scaling on long press when labels are provided")]
    public void Material3BottomNavigationBarShowsToolTipsWithTextScalingOnLongPressWhenLabelsAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        string label = "Foo";

        Widget BuildApp(TextScaler textScaler)
        {
            return new MediaQuery(
                data: new MediaQueryData(TextScaler: textScaler),
                child: new Localizations(
                    locale: new Locale("en", "US"),
                    delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                    child: new Directionality(
                        textDirection: TextDirection.Ltr,
                        child: new Navigator(onGenerateRoute: _ =>
                        {
                            return new MaterialPageRoute<object?>(builder: _ =>
                            {
                                return new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                items: [
                                    new BottomNavigationBarItem(
                                        label: label,
                                        icon: new Icon(Icons.AcUnit),
                                        tooltip: label),
                                    new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
                                ])));
                            });
                        }))));
        }

        tester.PumpWidget(BuildApp(textScaler: TextScaler.NoScaling));
        Finds.OneWidget(Find.Text(label));
        tester.LongPress(Find.Text(label));
        Finds.NWidgets(Find.Text(label), 2);
        Assert.Equal(20.0, tester.GetSize(Find.Text(label).Last).Height);
        tester.PumpAndSettle(TimeSpan.FromSeconds(2));

        tester.PumpWidget(BuildApp(textScaler: TextScaler.Linear(4.0)));
        Finds.OneWidget(Find.Text(label));
        tester.LongPress(Find.Text(label));
        Assert.Equal(80.0, tester.GetSize(Find.Text(label).Last).Height);
    }

    [Fact(DisplayName = "Different behaviour of tool tip in BottomNavigationBarItem")]
    public void DifferentBehaviourOfToolTipInBottomNavigationBarItem()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
            new BottomNavigationBarItem(label: "A", tooltip: "A tooltip", icon: new Icon(Icons.AcUnit)),
            new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert)),
            new BottomNavigationBarItem(label: "C", icon: new Icon(Icons.Cake), tooltip: "")
        ]))));

        Finds.OneWidget(Find.Text("A"));
        tester.LongPress(Find.Text("A"));
        Finds.OneWidget(Find.ByTooltip("A tooltip"));

        Finds.OneWidget(Find.Text("B"));
        tester.LongPress(Find.Text("B"));
        Finds.Nothing(Find.ByTooltip("B"));

        Finds.OneWidget(Find.Text("C"));
        tester.LongPress(Find.Text("C"));
        Finds.Nothing(Find.ByTooltip("C"));
    }

    [Fact(DisplayName = "Material2 - BottomNavigationBar paints circles")]
    public void Material2BottomNavigationBarPaintsCircles()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            textDirection: TextDirection.Ltr,
            bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ])));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<BottomNavigationBar>());
        PaintAssert.DoesNotPaint(box, PaintPattern.Paints.Circle());

        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(Ms(20));
        PaintAssert.Paints(box, PaintPattern.Paints.Circle(x: 200.0));

        tester.Tap(Find.Text("B"));
        tester.Pump();
        tester.Pump(Ms(20));
        PaintAssert.Paints(
            box,
            PaintPattern.Paints
                .Circle(x: 200.0)
                .Translate(x: 400.0)
                .Circle(x: 200.0));

        // Now we flip the directionality and verify that the circles switch positions.
        tester.PumpWidget(Boilerplate(
            useMaterial3: false,
            textDirection: TextDirection.Rtl,
            bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
                new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
            ])));

        PaintAssert.Paints(
            box,
            PaintPattern.Paints
                .Translate()
                .Save()
                .Translate(x: 400.0)
                .Circle(x: 200.0)
                .Restore()
                .Circle(x: 200.0));

        tester.Tap(Find.Text("A"));
        tester.Pump();
        tester.Pump(Ms(20));
        PaintAssert.Paints(
            box,
            PaintPattern.Paints
                .Translate(x: 0.0, y: 0.0)
                .Save()
                .Translate(x: 400.0)
                .Circle(x: 200.0)
                .Restore()
                .Circle(x: 200.0)
                .Translate(x: 400.0)
                .Circle(x: 200.0));
    }

    [Fact(DisplayName = "BottomNavigationBar inactiveIcon shown")]
    public void BottomNavigationBarInactiveIconShown()
    {
        using FrameworkDartTester tester = CreateTester();
        var filled = new ValueKey<string>("filled");
        var stroked = new ValueKey<string>("stroked");
        int selectedItem = 0;

        tester.PumpWidget(Boilerplate(
            textDirection: TextDirection.Ltr,
            bottomNavigationBar: new BottomNavigationBar(
                currentIndex: selectedItem,
                items: [
                    new BottomNavigationBarItem(
                        activeIcon: new Icon(Icons.Favorite, key: filled),
                        icon: new Icon(Icons.FavoriteBorder, key: stroked),
                        label: "Favorite"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ])));

        Finds.OneWidget(Find.ByKey(filled));
        Finds.Nothing(Find.ByKey(stroked));
        selectedItem = 1;

        tester.PumpWidget(Boilerplate(
            textDirection: TextDirection.Ltr,
            bottomNavigationBar: new BottomNavigationBar(
                currentIndex: selectedItem,
                items: [
                    new BottomNavigationBarItem(
                        activeIcon: new Icon(Icons.Favorite, key: filled),
                        icon: new Icon(Icons.FavoriteBorder, key: stroked),
                        label: "Favorite"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ])));

        Finds.Nothing(Find.ByKey(filled));
        Finds.OneWidget(Find.ByKey(stroked));
    }

    [Fact(DisplayName = "BottomNavigationBar.fixed semantics")]
    public void BottomNavigationBarFixedSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(
            textDirection: TextDirection.Ltr,
            bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm"),
                new BottomNavigationBarItem(icon: new Icon(Icons.HotTub), label: "Hot Tub")
            ])));

        ExpectSemantics(
            tester.GetSemantics(Find.Text("AC")),
            MatchesSemantics(
                label: "AC\nTab 1 of 3",
                textDirection: TextDirection.Ltr,
                isButton: true,
                isFocusable: true,
                isSelected: true,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true));
        ExpectSemantics(
            tester.GetSemantics(Find.Text("Alarm")),
            MatchesSemantics(
                label: "Alarm\nTab 2 of 3",
                textDirection: TextDirection.Ltr,
                isButton: true,
                isFocusable: true,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true));
        ExpectSemantics(
            tester.GetSemantics(Find.Text("Hot Tub")),
            MatchesSemantics(
                label: "Hot Tub\nTab 3 of 3",
                textDirection: TextDirection.Ltr,
                isButton: true,
                isFocusable: true,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true));
    }

    [Fact(DisplayName = "BottomNavigationBar.shifting semantics")]
    public void BottomNavigationBarShiftingSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(
            textDirection: TextDirection.Ltr,
            bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Shifting,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.HotTub), label: "Hot Tub")
                ])));

        ExpectSemantics(
            tester.GetSemantics(Find.Text("AC")),
            MatchesSemantics(
                label: "AC\nTab 1 of 3",
                textDirection: TextDirection.Ltr,
                isButton: true,
                isFocusable: true,
                isSelected: true,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true));
        ExpectSemantics(
            tester.GetSemantics(Find.Text("Alarm")),
            MatchesSemantics(
                label: "Alarm\nTab 2 of 3",
                textDirection: TextDirection.Ltr,
                isButton: true,
                isFocusable: true,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true));
        ExpectSemantics(
            tester.GetSemantics(Find.Text("Hot Tub")),
            MatchesSemantics(
                label: "Hot Tub\nTab 3 of 3",
                textDirection: TextDirection.Ltr,
                isButton: true,
                isFocusable: true,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true));
    }

    [Fact(DisplayName = "BottomNavigationBar handles items.length changes")]
    public void BottomNavigationBarHandlesItemsLengthChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/10322
        Widget BuildFrame(int itemCount)
        {
            return new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Fixed,
                items: Enumerable.Range(0, itemCount)
                    .Select<int, BottomNavigationBarItem>(itemIndex =>
                    {
                        return new BottomNavigationBarItem(icon: new Icon(Icons.Android), label: $"item {itemIndex}");
                    })
                    .ToList())));
        }

        tester.PumpWidget(BuildFrame(3));
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));
        Finds.Nothing(Find.Text("item 3"));

        tester.PumpWidget(BuildFrame(4));
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.OneWidget(Find.Text("item 2"));
        Finds.OneWidget(Find.Text("item 3"));

        tester.PumpWidget(BuildFrame(2));
        Finds.OneWidget(Find.Text("item 0"));
        Finds.OneWidget(Find.Text("item 1"));
        Finds.Nothing(Find.Text("item 2"));
        Finds.Nothing(Find.Text("item 3"));
    }

    [Fact(DisplayName = "BottomNavigationBar change backgroundColor test")]
    public void BottomNavigationBarChangeBackgroundColorTest()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for: https://github.com/flutter/flutter/issues/19653
        Color backgroundColor = MaterialColors.Red;

        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Scaffold(
                body: new Center(child: new ElevatedButton(
                    child: new Text("green"),
                    onPressed: () =>
                    {
                        setState(() =>
                        {
                            backgroundColor = MaterialColors.Green;
                        });
                    })),
                bottomNavigationBar: new BottomNavigationBar(
                    type: BottomNavigationBarType.Shifting,
                    items: [
                        new BottomNavigationBarItem(
                            label: "Page 1",
                            backgroundColor: backgroundColor,
                            icon: new Icon(Icons.Dashboard)),
                        new BottomNavigationBarItem(
                            label: "Page 2",
                            backgroundColor: backgroundColor,
                            icon: new Icon(Icons.Menu))
                    ]));
        })));

        Finder backgroundMaterial = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByWidgetPredicate(w =>
            {
                if (w is Material.Material material)
                {
                    return material.Type == MaterialType.Canvas;
                }
                return false;
            }));

        Assert.Equal(MaterialColors.Red, backgroundColor);
        Assert.Equal(MaterialColors.Red, tester.Widget<Material.Material>(backgroundMaterial).Color);
        tester.Tap(Find.Text("green"));
        tester.PumpAndSettle();
        Assert.Equal(MaterialColors.Green, backgroundColor);
        Assert.Equal(MaterialColors.Green, tester.Widget<Material.Material>(backgroundMaterial).Color);
    }

    private static Widget RunTest()
    {
        int currentIndex = 0;
        return new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Scaffold(bottomNavigationBar: new RepaintBoundary(child: new BottomNavigationBar(
                    type: BottomNavigationBarType.Shifting,
                    currentIndex: currentIndex,
                    onTap: index =>
                    {
                        setState(() =>
                        {
                            currentIndex = index;
                        });
                    },
                    items: [
                        new BottomNavigationBarItem(
                            label: "Red",
                            backgroundColor: MaterialColors.Red,
                            icon: new Icon(Icons.Dashboard)),
                        new BottomNavigationBarItem(
                            label: "Green",
                            backgroundColor: MaterialColors.Green,
                            icon: new Icon(Icons.Menu))
                    ])));
            }));
    }

    [Fact(DisplayName = "pump $pump")]
    public void PumpPump()
    {
        for (int pump = 1; pump < 9; pump++)
        {
            using FrameworkDartTester tester = CreateTester();
            tester.PumpWidget(RunTest());
            tester.Tap(Find.Text("Green"));

            for (int i = 0; i < pump; i++)
            {
                tester.Pump(Ms(30));
            }
            // golden: matchesGoldenFile('m2_bottom_navigation_bar.shifting_transition.${pump - 1}.png')
        }
    }

    private static Widget RunTest2()
    {
        int currentIndex = 0;

        return new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Scaffold(bottomNavigationBar: new RepaintBoundary(child: new BottomNavigationBar(
                type: BottomNavigationBarType.Shifting,
                currentIndex: currentIndex,
                onTap: index =>
                {
                    setState(() =>
                    {
                        currentIndex = index;
                    });
                },
                items: [
                    new BottomNavigationBarItem(
                        label: "Red",
                        backgroundColor: MaterialColors.Red,
                        icon: new Icon(Icons.Dashboard)),
                    new BottomNavigationBarItem(
                        label: "Green",
                        backgroundColor: MaterialColors.Green,
                        icon: new Icon(Icons.Menu))
                ])));
        }));
    }

    [Fact(DisplayName = "pump $pump")]
    public void PumpPump2()
    {
        for (int pump = 1; pump < 9; pump++)
        {
            using FrameworkDartTester tester = CreateTester();
            tester.PumpWidget(RunTest2());
            tester.Tap(Find.Text("Green"));

            for (int i = 0; i < pump; i++)
            {
                tester.Pump(Ms(30));
            }
            // golden: matchesGoldenFile('m3_bottom_navigation_bar.shifting_transition.${pump - 1}.png')
        }
    }

    [DebugOnlyFact(DisplayName = "BottomNavigationBar item label should not be nullable")]
    public void BottomNavigationBarItemLabelShouldNotBeNullable()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Shifting,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm))
                ])));
        });
    }

    [Fact(DisplayName =
        "BottomNavigationBar [showSelectedLabels]=false and [showUnselectedLabels]=false for shifting navbar, "
        + "expect that there is no rendered text")]
    public void BottomNavigationBarShowSelectedLabelsFalseAndShowUnselectedLabelsFalseForShiftingNavbarExp()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget widget = new MaterialApp(home: new StatefulBuilder(builder: (_, _) =>
        {
            return new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                showSelectedLabels: false,
                showUnselectedLabels: false,
                type: BottomNavigationBarType.Shifting,
                items: [
                    new BottomNavigationBarItem(
                        label: "Red",
                        backgroundColor: MaterialColors.Red,
                        icon: new Icon(Icons.Dashboard)),
                    new BottomNavigationBarItem(
                        label: "Green",
                        backgroundColor: MaterialColors.Green,
                        icon: new Icon(Icons.Menu))
                ]));
        }));
        tester.PumpWidget(widget);
        Finds.OneWidget(Find.Text("Red"));
        Finds.OneWidget(Find.Text("Green"));
        Assert.False(tester.Widget<Visibility>(Find.ByType<Visibility>().First).Visible);
        Assert.False(tester.Widget<Visibility>(Find.ByType<Visibility>().Last).Visible);
    }

    [Fact(DisplayName =
        "BottomNavigationBar [showSelectedLabels]=false and [showUnselectedLabels]=false for fixed navbar, "
        + "expect that there is no rendered text")]
    public void BottomNavigationBarShowSelectedLabelsFalseAndShowUnselectedLabelsFalseForFixedNavbarExpect()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, _) =>
        {
            return new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                showSelectedLabels: false,
                showUnselectedLabels: false,
                type: BottomNavigationBarType.Fixed,
                items: [
                    new BottomNavigationBarItem(
                        label: "Red",
                        backgroundColor: MaterialColors.Red,
                        icon: new Icon(Icons.Dashboard)),
                    new BottomNavigationBarItem(
                        label: "Green",
                        backgroundColor: MaterialColors.Green,
                        icon: new Icon(Icons.Menu))
                ]));
        })));
        Finds.OneWidget(Find.Text("Red"));
        Finds.OneWidget(Find.Text("Green"));
        Assert.False(tester.Widget<Visibility>(Find.ByType<Visibility>().First).Visible);
        Assert.False(tester.Widget<Visibility>(Find.ByType<Visibility>().Last).Visible);
    }

    [Fact(DisplayName =
        "BottomNavigationBar.fixed [showSelectedLabels]=false and [showUnselectedLabels]=false semantics")]
    public void BottomNavigationBarFixedShowSelectedLabelsFalseAndShowUnselectedLabelsFalseSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(
            textDirection: TextDirection.Ltr,
            bottomNavigationBar: new BottomNavigationBar(
                showSelectedLabels: false,
                showUnselectedLabels: false,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "Red"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Green")
                ])));

        ExpectSemantics(
            tester.GetSemantics(Find.Text("Red")),
            MatchesSemantics(
                label: "Red\nTab 1 of 2",
                textDirection: TextDirection.Ltr,
                isButton: true,
                isFocusable: true,
                isSelected: true,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true));
        ExpectSemantics(
            tester.GetSemantics(Find.Text("Green")),
            MatchesSemantics(
                label: "Green\nTab 2 of 2",
                textDirection: TextDirection.Ltr,
                isButton: true,
                isFocusable: true,
                hasSelectedState: true,
                hasTapAction: true,
                hasFocusAction: true));
    }

    [Fact(DisplayName =
        "BottomNavigationBar.shifting [showSelectedLabels]=false and [showUnselectedLabels]=false semantics")]
    public void BottomNavigationBarShiftingShowSelectedLabelsFalseAndShowUnselectedLabelsFalseSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(
            textDirection: TextDirection.Ltr,
            bottomNavigationBar: new BottomNavigationBar(
                showSelectedLabels: false,
                showUnselectedLabels: false,
                type: BottomNavigationBarType.Shifting,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "Red"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Green")
                ])));

        ExpectSemantics(
            tester.GetSemantics(Find.Text("Red")),
            MatchesSemantics(
                label: "Red\nTab 1 of 2",
                textDirection: TextDirection.Ltr,
                isButton: true,
                isFocusable: true,
                hasSelectedState: true,
                isSelected: true,
                hasTapAction: true,
                hasFocusAction: true));
        ExpectSemantics(
            tester.GetSemantics(Find.Text("Green")),
            MatchesSemantics(
                label: "Green\nTab 2 of 2",
                textDirection: TextDirection.Ltr,
                isButton: true,
                hasSelectedState: true,
                isFocusable: true,
                hasTapAction: true,
                hasFocusAction: true));
    }

    private FeedbackTester _feedback = null!;

    private void SetUp1()
    {
        _feedback = new FeedbackTester();
    }

    private void TearDown2()
    {
        _feedback.Dispose();
    }

    private static Widget FeedbackBoilerplate(bool? enableFeedback = null, bool? enableFeedbackTheme = null)
    {
        return new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBarTheme(
            data: new BottomNavigationBarThemeData(EnableFeedback: enableFeedbackTheme),
            child: new BottomNavigationBar(
                enableFeedback: enableFeedback,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));
    }

    [Fact(DisplayName = "BottomNavigationBar with enabled feedback")]
    public void BottomNavigationBarWithEnabledFeedback()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        bool enableFeedback = true;

        tester.PumpWidget(FeedbackBoilerplate(enableFeedback: enableFeedback));

        tester.Tap(Find.ByType<InkResponse>().First);
        tester.PumpAndSettle();
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "BottomNavigationBar with disabled feedback")]
    public void BottomNavigationBarWithDisabledFeedback()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        bool enableFeedback = false;

        tester.PumpWidget(FeedbackBoilerplate(enableFeedback: enableFeedback));

        tester.Tap(Find.ByType<InkResponse>().First);
        tester.PumpAndSettle();
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "BottomNavigationBar with enabled feedback by default")]
    public void BottomNavigationBarWithEnabledFeedbackByDefault()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(FeedbackBoilerplate());

        tester.Tap(Find.ByType<InkResponse>().First);
        tester.PumpAndSettle();
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "BottomNavigationBar with disabled feedback using BottomNavigationBarTheme")]
    public void BottomNavigationBarWithDisabledFeedbackUsingBottomNavigationBarTheme()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        bool enableFeedbackTheme = false;

        tester.PumpWidget(FeedbackBoilerplate(enableFeedbackTheme: enableFeedbackTheme));

        tester.Tap(Find.ByType<InkResponse>().First);
        tester.PumpAndSettle();
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "BottomNavigationBar.enableFeedback overrides BottomNavigationBarTheme.enableFeedback")]
    public void BottomNavigationBarEnableFeedbackOverridesBottomNavigationBarThemeEnableFeedback()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        bool enableFeedbackTheme = false;
        bool enableFeedback = true;

        tester.PumpWidget(FeedbackBoilerplate(
            enableFeedbackTheme: enableFeedbackTheme,
            enableFeedback: enableFeedback));

        tester.Tap(Find.ByType<InkResponse>().First);
        tester.PumpAndSettle();
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "BottomNavigationBar excludes semantics")]
    public void BottomNavigationBarExcludesSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
            new BottomNavigationBarItem(label: "A", icon: new Icon(Icons.AcUnit)),
            new BottomNavigationBarItem(label: "B", icon: new Icon(Icons.BatteryAlert))
        ]))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(children: [
                            new TestSemantics(
                                flags: SemanticsFlags.ScopesRoute,
                                children: [
                                    new TestSemantics(
                                        flags: SemanticsFlags.IsButton
                                        | SemanticsFlags.IsFocusable
                                        | SemanticsFlags.HasSelectedState
                                        | SemanticsFlags.IsSelected,
                                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                        label: "A\nTab 1 of 2",
                                        textDirection: TextDirection.Ltr),
                                    new TestSemantics(
                                        flags: SemanticsFlags.IsButton
                                        | SemanticsFlags.IsFocusable
                                        | SemanticsFlags.HasSelectedState,
                                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                        label: "B\nTab 2 of 2",
                                        textDirection: TextDirection.Ltr)
                                ])
                        ])
                    ])
            ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Material2 - BottomNavigationBar default layout")]
    public void Material2BottomNavigationBarDefaultLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Key icon0 = new UniqueKey();
        Key icon1 = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Builder(builder: _ =>
            {
                return new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                    new BottomNavigationBarItem(
                        icon: new SizedBox(key: icon0, width: 200, height: 10),
                        label: "Title0"),
                    new BottomNavigationBarItem(
                        icon: new SizedBox(key: icon1, width: 200, height: 10),
                        label: "Title1")
                ]));
            })));
        Assert.Equal(
            new Size(800, MaterialConstants.BottomNavigationBarHeight),
            tester.GetSize(Find.ByType<BottomNavigationBar>()));
        Assert.Equal(
            Rect.FromLTRB(0, 600 - MaterialConstants.BottomNavigationBarHeight, 800, 600),
            tester.GetRect(Find.ByType<BottomNavigationBar>()));

        // The height of the navigation bar is kBottomNavigationBarHeight = 56
        // The top of the navigation bar is 600 - 56 = 544
        // The top and bottom of the selected item is defined by its centered icon/label column:
        //   top = 544 + ((56 - (10 + 10)) / 2) = 562
        //   bottom = top + 10 + 10 = 582
        Assert.Equal(560.0, tester.GetRect(Find.ByKey(icon0)).Top);
        Assert.Equal(584.0, tester.GetRect(Find.Text("Title0")).Bottom);

        // The items are padded horizontally according to
        // MainAxisAlignment.spaceAround. Left/right padding is:
        // 800 - (200 * 2) / 4 = 100
        // The layout of the unselected item's label is slightly different; not
        // checking that here.
        Assert.Equal(Rect.FromLTRB(158.0, 570.0, 242.0, 584.0), tester.GetRect(Find.Text("Title0")));
        Assert.Equal(Rect.FromLTRB(100.0, 560.0, 300.0, 570.0), tester.GetRect(Find.ByKey(icon0)));
        Assert.Equal(Rect.FromLTRB(500.0, 560.0, 700.0, 570.0), tester.GetRect(Find.ByKey(icon1)));
    }

    [Fact(DisplayName = "Material3 - BottomNavigationBar default layout")]
    public void Material3BottomNavigationBarDefaultLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Key icon0 = new UniqueKey();
        Key icon1 = new UniqueKey();
        double iconHeight = 10;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: _ =>
        {
            return new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(
                    icon: new SizedBox(key: icon0, width: 200, height: iconHeight),
                    label: "Title0"),
                new BottomNavigationBarItem(
                    icon: new SizedBox(key: icon1, width: 200, height: iconHeight),
                    label: "Title1")
            ]));
        })));
        Assert.Equal(
            new Size(800, MaterialConstants.BottomNavigationBarHeight),
            tester.GetSize(Find.ByType<BottomNavigationBar>()));
        Assert.Equal(
            Rect.FromLTRB(0, 600 - MaterialConstants.BottomNavigationBarHeight, 800, 600),
            tester.GetRect(Find.ByType<BottomNavigationBar>()));

        double navigationBarTop = 600 - MaterialConstants.BottomNavigationBarHeight; // 544
        double selectedFontSize = 14.0;
        double m3LineHeight = 1.43;
        double labelHeight = Math.Floor(selectedFontSize * m3LineHeight); // 20
        double navigationTileVerticalPadding = selectedFontSize / 2; // 7.0
        double navigationTileHeight = iconHeight + labelHeight + 2 * navigationTileVerticalPadding;

        // Navigation tiles parent is a Row with crossAxisAlignment set to center.
        double navigationTileVerticalOffset = (MaterialConstants.BottomNavigationBarHeight - navigationTileHeight)
            / 2;

        double iconTop = navigationBarTop + navigationTileVerticalOffset + navigationTileVerticalPadding;
        double labelBottom = 600 - (navigationTileVerticalOffset + navigationTileVerticalPadding);

        Assert.Equal(iconTop, tester.GetRect(Find.ByKey(icon0)).Top);
        Assert.Equal(labelBottom, tester.GetRect(Find.Text("Title0")).Bottom);

        // The items are padded horizontally according to
        // MainAxisAlignment.spaceAround. Left/right padding is:
        // 800 - (200 * 2) / 4 = 100
        // The layout of the unselected item's label is slightly different; not
        // checking that here.
        double firstLabelWidth = tester.GetSize(Find.Text("Title0")).Width;
        double itemsWidth = 800 / 2.0; // 2 items.
        double firstLabelCenter = itemsWidth / 2;
        Assert.Equal(
            Rect.FromLTRB(
                firstLabelCenter - firstLabelWidth / 2,
                labelBottom - labelHeight,
                firstLabelCenter + firstLabelWidth / 2,
                labelBottom),
            tester.GetRect(Find.Text("Title0")));
        Assert.Equal(Rect.FromLTRB(100.0, iconTop, 300.0, iconTop + iconHeight), tester.GetRect(Find.ByKey(icon0)));
        Assert.Equal(Rect.FromLTRB(500.0, iconTop, 700.0, iconTop + iconHeight), tester.GetRect(Find.ByKey(icon1)));
    }

    [Fact(DisplayName = "Material2 - BottomNavigationBar centered landscape layout")]
    public void Material2BottomNavigationBarCenteredLandscapeLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Key icon0 = new UniqueKey();
        Key icon1 = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Builder(builder: _ =>
            {
                return new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                    landscapeLayout: BottomNavigationBarLandscapeLayout.Centered,
                    items: [
                        new BottomNavigationBarItem(
                            icon: new SizedBox(key: icon0, width: 200, height: 10),
                            label: "Title0"),
                        new BottomNavigationBarItem(
                            icon: new SizedBox(key: icon1, width: 200, height: 10),
                            label: "Title1")
                    ]));
            })));

        Assert.Equal(
            new Size(800, MaterialConstants.BottomNavigationBarHeight),
            tester.GetSize(Find.ByType<BottomNavigationBar>()));
        Assert.Equal(
            Rect.FromLTRB(0, 600 - MaterialConstants.BottomNavigationBarHeight, 800, 600),
            tester.GetRect(Find.ByType<BottomNavigationBar>()));

        // The items are laid out as in the default case, within width = 600
        // (the "portrait" width) and the result is centered with the
        // landscape width = 800.
        // So item 0's left edges are:
        // ((800 - 600) / 2) + ((600 - 400) / 4) = 150.
        // Item 1's right edge is:
        // 800 - 150 = 650
        // The layout of the unselected item's label is slightly different; not
        // checking that here.
        Assert.Equal(Rect.FromLTRB(208.0, 570.0, 292.0, 584.0), tester.GetRect(Find.Text("Title0")));
        Assert.Equal(Rect.FromLTRB(150.0, 560.0, 350.0, 570.0), tester.GetRect(Find.ByKey(icon0)));
        Assert.Equal(Rect.FromLTRB(450.0, 560.0, 650.0, 570.0), tester.GetRect(Find.ByKey(icon1)));
    }

    [Fact(DisplayName = "Material3 - BottomNavigationBar centered landscape layout")]
    public void Material3BottomNavigationBarCenteredLandscapeLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Key icon0 = new UniqueKey();
        Key icon1 = new UniqueKey();
        double iconWidth = 200;
        double iconHeight = 10;

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: _ =>
        {
            return new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                landscapeLayout: BottomNavigationBarLandscapeLayout.Centered,
                items: [
                    new BottomNavigationBarItem(
                        icon: new SizedBox(key: icon0, width: iconWidth, height: iconHeight),
                        label: "Title0"),
                    new BottomNavigationBarItem(
                        icon: new SizedBox(key: icon1, width: iconWidth, height: iconHeight),
                        label: "Title1")
                ]));
        })));

        Assert.Equal(
            new Size(800, MaterialConstants.BottomNavigationBarHeight),
            tester.GetSize(Find.ByType<BottomNavigationBar>()));
        Assert.Equal(
            Rect.FromLTRB(0, 600 - MaterialConstants.BottomNavigationBarHeight, 800, 600),
            tester.GetRect(Find.ByType<BottomNavigationBar>()));

        double navigationBarTop = 600 - MaterialConstants.BottomNavigationBarHeight; // 544
        double selectedFontSize = 14.0;
        double m3LineHeight = 1.43;
        double labelHeight = Math.Floor(selectedFontSize * m3LineHeight); // 20
        double navigationTileVerticalPadding = selectedFontSize / 2; // 7.0
        double navigationTileHeight = iconHeight + labelHeight + 2 * navigationTileVerticalPadding;

        // Navigation tiles parent is a Row with crossAxisAlignment sets to center.
        double navigationTileVerticalOffset = (MaterialConstants.BottomNavigationBarHeight - navigationTileHeight)
            / 2;

        double iconTop = navigationBarTop + navigationTileVerticalOffset + navigationTileVerticalPadding;
        double labelBottom = 600 - (navigationTileVerticalOffset + navigationTileVerticalPadding);

        // The items are laid out as in the default case, within width = 600
        // (the "portrait" width) and the result is centered with the
        // landscape width = 800.
        // So item 0's left edges are:
        // ((800 - 600) / 2) + ((600 - 400) / 4) = 150.
        // Item 1's right edge is:
        // 800 - 150 = 650
        // The layout of the unselected item's label is slightly different; not
        // checking that here.
        double firstLabelWidth = tester.GetSize(Find.Text("Title0")).Width;
        double itemWidth = iconWidth; // 200
        double firstItemLeft = 150;
        double firstLabelCenter = firstItemLeft + itemWidth / 2; // 250

        Assert.Equal(
            Rect.FromLTRB(
                firstLabelCenter - firstLabelWidth / 2,
                labelBottom - labelHeight,
                firstLabelCenter + firstLabelWidth / 2,
                labelBottom),
            tester.GetRect(Find.Text("Title0")));
        Assert.Equal(Rect.FromLTRB(150.0, iconTop, 350.0, iconTop + iconHeight), tester.GetRect(Find.ByKey(icon0)));
        Assert.Equal(Rect.FromLTRB(450.0, iconTop, 650.0, iconTop + iconHeight), tester.GetRect(Find.ByKey(icon1)));
    }

    [Fact(DisplayName = "Material2 - BottomNavigationBar linear landscape layout")]
    public void Material2BottomNavigationBarLinearLandscapeLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Key icon0 = new UniqueKey();
        Key icon1 = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Builder(builder: _ =>
            {
                return new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                    landscapeLayout: BottomNavigationBarLandscapeLayout.Linear,
                    items: [
                        new BottomNavigationBarItem(
                            icon: new SizedBox(key: icon0, width: 100, height: 20),
                            label: "Title0"),
                        new BottomNavigationBarItem(
                            icon: new SizedBox(key: icon1, width: 100, height: 20),
                            label: "Title1")
                    ]));
            })));

        Assert.Equal(
            new Size(800, MaterialConstants.BottomNavigationBarHeight),
            tester.GetSize(Find.ByType<BottomNavigationBar>()));
        Assert.Equal(
            Rect.FromLTRB(0, 600 - MaterialConstants.BottomNavigationBarHeight, 800, 600),
            tester.GetRect(Find.ByType<BottomNavigationBar>()));

        // The items are laid out as in the default case except each
        // item's icon/label is arranged in a row, with 8 pixels in
        // between the icon and label.  The layout of the unselected
        // item's label is slightly different; not checking that here.
        Assert.Equal(Rect.FromLTRB(212.0, 565.0, 296.0, 579.0), tester.GetRect(Find.Text("Title0")));
        Assert.Equal(Rect.FromLTRB(104.0, 562.0, 204.0, 582.0), tester.GetRect(Find.ByKey(icon0)));
        Assert.Equal(Rect.FromLTRB(504.0, 562.0, 604.0, 582.0), tester.GetRect(Find.ByKey(icon1)));
    }

    [Fact(DisplayName = "Material3 - BottomNavigationBar linear landscape layout")]
    public void Material3BottomNavigationBarLinearLandscapeLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Key icon0 = new UniqueKey();
        Key icon1 = new UniqueKey();
        double iconWidth = 100;
        double iconHeight = 20;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(),
            home: new Builder(builder: _ =>
            {
                return new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                    landscapeLayout: BottomNavigationBarLandscapeLayout.Linear,
                    items: [
                        new BottomNavigationBarItem(
                            icon: new SizedBox(key: icon0, width: iconWidth, height: iconHeight),
                            label: "Title0"),
                        new BottomNavigationBarItem(
                            icon: new SizedBox(key: icon1, width: iconWidth, height: iconHeight),
                            label: "Title1")
                    ]));
            })));

        Assert.Equal(
            new Size(800, MaterialConstants.BottomNavigationBarHeight),
            tester.GetSize(Find.ByType<BottomNavigationBar>()));
        Assert.Equal(
            Rect.FromLTRB(0, 600 - MaterialConstants.BottomNavigationBarHeight, 800, 600),
            tester.GetRect(Find.ByType<BottomNavigationBar>()));

        double navigationBarTop = 600 - MaterialConstants.BottomNavigationBarHeight; // 544
        double selectedFontSize = 14.0;
        double m3LineHeight = 1.43;
        double labelHeight = Math.Floor(selectedFontSize * m3LineHeight); // 20
        double navigationTileVerticalPadding = selectedFontSize / 2; // 7.0
        // Icon and label are in the same row.
        double navigationTileHeight = Math.Max(iconHeight, labelHeight) + 2 * navigationTileVerticalPadding;

        // Navigation tiles parent is a Row with crossAxisAlignment sets to center.
        double navigationTileVerticalOffset = (MaterialConstants.BottomNavigationBarHeight - navigationTileHeight)
            / 2;

        double iconTop = navigationBarTop + navigationTileVerticalOffset + navigationTileVerticalPadding;
        double labelBottom = 600 - (navigationTileVerticalOffset + navigationTileVerticalPadding);

        // The items are laid out as in the default case except each
        // item's icon/label is arranged in a row, with 8 pixels in
        // between the icon and label.  The layout of the unselected
        // item's label is slightly different; not checking that here.
        double itemFullWith = 800 / 2.0; // Two items in the navigation bar.
        double separatorWidth = 8;
        double firstLabelWidth = tester.GetSize(Find.Text("Title0")).Width;
        double firstItemContentWidth = iconWidth + separatorWidth + firstLabelWidth;
        double firstItemLeft = itemFullWith / 2 - firstItemContentWidth / 2;
        double secondLabelWidth = tester.GetSize(Find.Text("Title1")).Width;
        double secondItemContentWidth = iconWidth + separatorWidth + secondLabelWidth;
        double secondItemLeft = itemFullWith + itemFullWith / 2 - secondItemContentWidth / 2;

        Assert.Equal(
            Rect.FromLTRB(
                firstItemLeft + iconWidth + separatorWidth,
                labelBottom - labelHeight,
                firstItemLeft + iconWidth + separatorWidth + firstLabelWidth,
                labelBottom),
            tester.GetRect(Find.Text("Title0")));
        Assert.Equal(
            Rect.FromLTRB(firstItemLeft, iconTop, firstItemLeft + iconWidth, iconTop + iconHeight),
            tester.GetRect(Find.ByKey(icon0)));
        Assert.Equal(
            Rect.FromLTRB(secondItemLeft, iconTop, secondItemLeft + iconWidth, iconTop + iconHeight),
            tester.GetRect(Find.ByKey(icon1)));
    }

    [Fact(DisplayName = "BottomNavigationBar linear landscape layout label RenderFlex overflow")]
    public void BottomNavigationBarLinearLandscapeLayoutLabelRenderFlexOverflow()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/112163
        tester.View.PhysicalSize = new Size(540, 340);

        tester.PumpWidget(new MaterialApp(home: new Builder(builder: _ =>
        {
            return new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                type: BottomNavigationBarType.Fixed,
                landscapeLayout: BottomNavigationBarLandscapeLayout.Linear,
                items: [
                    new BottomNavigationBarItem(
                        icon: new Icon(Icons.HomeRounded),
                        label: "Home Challenges",
                        backgroundColor: MaterialColors.Grey,
                        tooltip: ""),
                    new BottomNavigationBarItem(
                        icon: new Icon(Icons.DateRangeRounded),
                        label: "Daily Challenges",
                        backgroundColor: MaterialColors.Grey,
                        tooltip: ""),
                    new BottomNavigationBarItem(
                        icon: new Icon(Icons.WindPower),
                        label: "Awards Challenges",
                        backgroundColor: MaterialColors.Grey,
                        tooltip: ""),
                    new BottomNavigationBarItem(
                        icon: new Icon(Icons.BarChartRounded),
                        label: "Statistics Challenges",
                        backgroundColor: MaterialColors.Grey,
                        tooltip: "")
                ]));
        })));

        // golden: matchesGoldenFile('bottom_navigation_bar.label_overflow.png')
    }

    [Fact(DisplayName = "BottomNavigationBar keys passed through")]
    public void BottomNavigationBarKeysPassedThrough()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new ValueKey<string>("key1");
        var key2 = new ValueKey<string>("key2");

        tester.PumpWidget(Boilerplate(
            textDirection: TextDirection.Ltr,
            bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(key: key1, icon: new Icon(Icons.FavoriteBorder), label: "Favorite"),
                new BottomNavigationBarItem(key: key2, icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ])));

        Finds.OneWidget(Find.ByKey(key1));
        Finds.OneWidget(Find.ByKey(key2));
    }

    [Fact(DisplayName = "BottomNavigationBar and BottomNavigationBarItem render at zero size")]
    public void BottomNavigationBarAndBottomNavigationBarItemRenderAtZeroSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox
            .Shrink(child: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
            new BottomNavigationBarItem(icon: new Icon(Icons.FavoriteBorder), label: "X"),
            new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Y")
        ]))))));
        Finder xText = Find.Text("X");
        Assert.True(tester.GetSize(xText).IsEmpty);
    }

    [Fact(DisplayName = "BottomNavigationBarItem.semanticsLabel overrides Text semantics")]
    public void BottomNavigationBarItemSemanticsLabelOverridesTextSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Boilerplate(
            textDirection: TextDirection.Ltr,
            bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(
                    icon: new Icon(Icons.AcUnit),
                    label: "A",
                    semanticsLabel: "Custom A label"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "B")
            ])));

        ExpectSemantics(tester.GetSemantics(Find.Text("A")), ContainsSemantics(label: "Custom A label\nTab 1 of 2"));

        ExpectSemantics(tester.GetSemantics(Find.Text("B")), ContainsSemantics(label: "B\nTab 2 of 2"));
    }

    private static Widget Boilerplate(
        TextDirection textDirection,
        Widget? bottomNavigationBar = null,
        bool? useMaterial3 = null)
    {
        return new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3),
            home: new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
                child: new Directionality(
                    textDirection: textDirection,
                    child: new MediaQuery(
                        data: new MediaQueryData(),
                        child: new Material.Material(child: new Scaffold(bottomNavigationBar: bottomNavigationBar))))));
    }

    private static double GetOpacity(FrameworkDartTester tester, string textValue)
    {
        FadeTransition opacityWidget = tester.Widget<FadeTransition>(Find.Ancestor(
            of: Find.Text(textValue),
            matching: Find.ByType<FadeTransition>()).First);
        return opacityWidget.Opacity.Value;
    }

    private static Material.Material GetMaterial(FrameworkDartTester tester)
    {
        return tester.FirstWidget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<Material.Material>()));
    }

    private static TextStyle IconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style!;
    }

    private static EdgeInsets ItemPadding(FrameworkDartTester tester, IconData icon)
    {
        return tester.Widget<Padding>(Find.Descendant(
            of: Find.Ancestor(of: Find.ByIcon(icon), matching: Find.ByType<InkResponse>()),
            matching: Find.ByType<Padding>()).First).Insets.Resolve(TextDirection.Ltr);
    }
}
