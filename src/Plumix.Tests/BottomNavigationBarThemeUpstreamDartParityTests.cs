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

// Dart parity source: material_ui/test/bottom_navigation_bar_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BottomNavigationBarThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "BottomNavigationBarThemeData copyWith, ==, hashCode basics")]
    public void BottomNavigationBarThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new BottomNavigationBarThemeData().CopyWith(), new BottomNavigationBarThemeData());
        Assert.Equal(
            new BottomNavigationBarThemeData().CopyWith().GetHashCode(),
            new BottomNavigationBarThemeData().GetHashCode());
    }

    [Fact(DisplayName = "BottomNavigationBarThemeData lerp special cases")]
    public void BottomNavigationBarThemeDataLerpSpecialCases()
    {
        var data = new BottomNavigationBarThemeData();
        Assert.True(ReferenceEquals(BottomNavigationBarThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName = "BottomNavigationBarThemeData defaults")]
    public void BottomNavigationBarThemeDataDefaults()
    {
        var themeData = new BottomNavigationBarThemeData();
        Assert.Null(themeData.BackgroundColor);
        Assert.Null(themeData.Elevation);
        Assert.Null(themeData.SelectedIconTheme);
        Assert.Null(themeData.UnselectedIconTheme);
        Assert.Null(themeData.SelectedItemColor);
        Assert.Null(themeData.UnselectedItemColor);
        Assert.Null(themeData.SelectedLabelStyle);
        Assert.Null(themeData.UnselectedLabelStyle);
        Assert.Null(themeData.ShowSelectedLabels);
        Assert.Null(themeData.ShowUnselectedLabels);
        Assert.Null(themeData.Type);
        Assert.Null(themeData.LandscapeLayout);
        Assert.Null(themeData.MouseCursor);

        var theme = new BottomNavigationBarTheme(data: new BottomNavigationBarThemeData(), child: new SizedBox());
        Assert.Null(theme.Data.BackgroundColor);
        Assert.Null(theme.Data.Elevation);
        Assert.Null(theme.Data.SelectedIconTheme);
        Assert.Null(theme.Data.UnselectedIconTheme);
        Assert.Null(theme.Data.SelectedItemColor);
        Assert.Null(theme.Data.UnselectedItemColor);
        Assert.Null(theme.Data.SelectedLabelStyle);
        Assert.Null(theme.Data.UnselectedLabelStyle);
        Assert.Null(theme.Data.ShowSelectedLabels);
        Assert.Null(theme.Data.ShowUnselectedLabels);
        Assert.Null(theme.Data.Type);
        Assert.Null(themeData.LandscapeLayout);
        Assert.Null(themeData.MouseCursor);
    }

    [DebugOnlyFact(DisplayName = "Default BottomNavigationBarThemeData debugFillProperties")]
    public void DefaultBottomNavigationBarThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new BottomNavigationBarThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "BottomNavigationBarThemeData implements debugFillProperties")]
    public void BottomNavigationBarThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new BottomNavigationBarThemeData(
            BackgroundColor: new Color(0xfffffff0),
            Elevation: 10.0,
            SelectedIconTheme: new IconThemeData(Size: 1.0),
            UnselectedIconTheme: new IconThemeData(Size: 2.0),
            SelectedItemColor: new Color(0xfffffff1),
            UnselectedItemColor: new Color(0xfffffff2),
            SelectedLabelStyle: new TextStyle(FontSize: 3.0),
            UnselectedLabelStyle: new TextStyle(FontSize: 4.0),
            ShowSelectedLabels: true,
            ShowUnselectedLabels: true,
            Type: BottomNavigationBarType.Fixed,
            MouseCursor: WidgetStateMouseCursor.Clickable).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal($"backgroundColor: {new Color(0xfffffff0)}", description[0]);
        Assert.Equal("elevation: 10.0", description[1]);

        // Ignore instance address for IconThemeData.
        Assert.True(description[2].Contains("selectedIconTheme: IconThemeData"));
        Assert.True(description[2].Contains("(size: 1.0)"));
        Assert.True(description[3].Contains("unselectedIconTheme: IconThemeData"));
        Assert.True(description[3].Contains("(size: 2.0)"));

        Assert.Equal($"selectedItemColor: {new Color(0xfffffff1)}", description[4]);
        Assert.Equal($"unselectedItemColor: {new Color(0xfffffff2)}", description[5]);
        Assert.Equal("selectedLabelStyle: TextStyle(inherit: true, size: 3.0)", description[6]);
        Assert.Equal("unselectedLabelStyle: TextStyle(inherit: true, size: 4.0)", description[7]);
        Assert.Equal("showSelectedLabels: true", description[8]);
        Assert.Equal("showUnselectedLabels: true", description[9]);
        Assert.Equal("type: BottomNavigationBarType.fixed", description[10]);
        Assert.Equal("mouseCursor: WidgetStateMouseCursor(clickable)", description[11]);
    }

    [DebugOnlyFact(DisplayName = "BottomNavigationBar is themeable")]
    public void BottomNavigationBarIsThemeable()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0xFF000001);
        var selectedItemColor = new Color(0xFF000002);
        var unselectedItemColor = new Color(0xFF000003);
        var selectedIconTheme = new IconThemeData(Size: 10);
        var unselectedIconTheme = new IconThemeData(Size: 11);
        var selectedTextStyle = new TextStyle(FontSize: 22);
        var unselectedTextStyle = new TextStyle(FontSize: 21);
        double elevation = 9.0;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomNavigationBarTheme: new BottomNavigationBarThemeData(
                BackgroundColor: backgroundColor,
                SelectedItemColor: selectedItemColor,
                UnselectedItemColor: unselectedItemColor,
                SelectedIconTheme: selectedIconTheme,
                UnselectedIconTheme: unselectedIconTheme,
                Elevation: elevation,
                ShowUnselectedLabels: true,
                ShowSelectedLabels: true,
                Type: BottomNavigationBarType.Fixed,
                SelectedLabelStyle: selectedTextStyle,
                UnselectedLabelStyle: unselectedTextStyle,
                MouseCursor: WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Selected))
                    {
                        return SystemMouseCursors.Grab;
                    }
                    return SystemMouseCursors.Move;
                }))),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        Finder findACTransform = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.Ancestor(of: Find.Text("AC"), matching: Find.ByType<Transform>()));
        Finder findAlarmTransform = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.Ancestor(of: Find.Text("Alarm"), matching: Find.ByType<Transform>()));
        TextStyle selectedFontStyle = tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!;
        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);
        Assert.Equal(selectedFontStyle.FontSize, selectedFontStyle.FontSize);
        // Unselected label has a font size of 22 but is scaled down to be font size 21.
        Assert.Equal(
            Matrix4.Diagonal3(Vector3.All(unselectedTextStyle.FontSize!.Value / selectedTextStyle.FontSize!.Value)),
            tester.FirstWidget<Transform>(findAlarmTransform).Matrix);
        Assert.Equal(selectedItemColor, selectedIcon.Color);
        Assert.Equal(selectedIconTheme.Size, selectedIcon.FontSize);
        Assert.Equal(unselectedItemColor, unselectedIcon.Color);
        Assert.Equal(unselectedIconTheme.Size, unselectedIcon.FontSize);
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
        Assert.Equal(elevation, Material(tester).Elevation);
        Assert.Equal(backgroundColor, Material(tester).Color);

        Offset selectedBarItem = tester.GetCenter(findACTransform);
        Offset unselectedBarItem = tester.GetCenter(findAlarmTransform);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(selectedBarItem);
        tester.PumpAndSettle();
        Assert.Equal(
            SystemMouseCursors.Grab,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(unselectedBarItem);
        tester.PumpAndSettle();
        Assert.Equal(
            SystemMouseCursors.Move,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [DebugOnlyFact(DisplayName = "BottomNavigationBar properties are taken over the theme values")]
    public void BottomNavigationBarPropertiesAreTakenOverTheThemeValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeBackgroundColor = new Color(0xFF000001);
        var themeSelectedItemColor = new Color(0xFF000002);
        var themeUnselectedItemColor = new Color(0xFF000003);
        var themeSelectedIconTheme = new IconThemeData(Size: 10);
        var themeUnselectedIconTheme = new IconThemeData(Size: 11);
        var themeSelectedTextStyle = new TextStyle(FontSize: 22);
        var themeUnselectedTextStyle = new TextStyle(FontSize: 21);
        double themeElevation = 9.0;
        BottomNavigationBarLandscapeLayout themeLandscapeLayout = BottomNavigationBarLandscapeLayout.Centered;
        WidgetStateMouseCursor themeCursor = WidgetStateMouseCursor.Clickable;

        var backgroundColor = new Color(0xFF000004);
        var selectedItemColor = new Color(0xFF000005);
        var unselectedItemColor = new Color(0xFF000006);
        var selectedIconTheme = new IconThemeData(Size: 15);
        var unselectedIconTheme = new IconThemeData(Size: 16);
        var selectedTextStyle = new TextStyle(FontSize: 25);
        var unselectedTextStyle = new TextStyle(FontSize: 26);
        double elevation = 7.0;
        BottomNavigationBarLandscapeLayout landscapeLayout = BottomNavigationBarLandscapeLayout.Spread;
        WidgetStateMouseCursor cursor = WidgetStateMouseCursor.Textable;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomNavigationBarTheme: new BottomNavigationBarThemeData(
                BackgroundColor: themeBackgroundColor,
                SelectedItemColor: themeSelectedItemColor,
                UnselectedItemColor: themeUnselectedItemColor,
                SelectedIconTheme: themeSelectedIconTheme,
                UnselectedIconTheme: themeUnselectedIconTheme,
                Elevation: themeElevation,
                ShowUnselectedLabels: false,
                ShowSelectedLabels: false,
                Type: BottomNavigationBarType.Shifting,
                SelectedLabelStyle: themeSelectedTextStyle,
                UnselectedLabelStyle: themeUnselectedTextStyle,
                LandscapeLayout: themeLandscapeLayout,
                MouseCursor: themeCursor)),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(
                backgroundColor: backgroundColor,
                selectedItemColor: selectedItemColor,
                unselectedItemColor: unselectedItemColor,
                selectedIconTheme: selectedIconTheme,
                unselectedIconTheme: unselectedIconTheme,
                elevation: elevation,
                showUnselectedLabels: true,
                showSelectedLabels: true,
                type: BottomNavigationBarType.Fixed,
                selectedLabelStyle: selectedTextStyle,
                unselectedLabelStyle: unselectedTextStyle,
                landscapeLayout: landscapeLayout,
                mouseCursor: cursor,
                items: [
                    new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                    new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
                ]))));

        Finder FindDescendantOfBottomNavigationBar(Finder finder)
        {
            return Find.Descendant(of: Find.ByType<BottomNavigationBar>(), matching: finder);
        }

        TextStyle selectedFontStyle = tester.RenderObject<RenderParagraph>(Find.Text("AC")).Text.Style!;
        TextStyle selectedIcon = IconStyle(tester, Icons.AcUnit);
        TextStyle unselectedIcon = IconStyle(tester, Icons.AccessAlarm);
        Assert.Equal(selectedFontStyle.FontSize, selectedFontStyle.FontSize);
        // Unselected label has a font size of 22 but is scaled down to be font size 21.
        Assert.Equal(
            Matrix4.Diagonal3(Vector3.All(unselectedTextStyle.FontSize!.Value / selectedTextStyle.FontSize!.Value)),
            tester.FirstWidget<Transform>(FindDescendantOfBottomNavigationBar(Find.Ancestor(
                of: Find.Text("Alarm"),
                matching: Find.ByType<Transform>()))).Matrix);
        Assert.Equal(selectedItemColor, selectedIcon.Color);
        Assert.Equal(selectedIconTheme.Size, selectedIcon.FontSize);
        Assert.Equal(unselectedItemColor, unselectedIcon.Color);
        Assert.Equal(unselectedIconTheme.Size, unselectedIcon.FontSize);
        // There should not be any [Opacity] or [FadeTransition] widgets
        // since showUnselectedLabels and showSelectedLabels are true.
        Finder findOpacity = FindDescendantOfBottomNavigationBar(Find.ByType<Opacity>());
        Finder findFadeTransition = FindDescendantOfBottomNavigationBar(Find.ByType<FadeTransition>());
        Finds.Nothing(findOpacity);
        Finds.Nothing(findFadeTransition);
        Assert.Equal(elevation, Material(tester).Elevation);
        Assert.Equal(backgroundColor, Material(tester).Color);

        Offset barItem = tester.GetCenter(FindDescendantOfBottomNavigationBar(Find.Ancestor(
            of: Find.Text("AC"),
            matching: Find.ByType<Transform>())));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(barItem);
        tester.PumpAndSettle();
        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Fact(DisplayName = "BottomNavigationBarTheme can be used to hide all labels")]
    public void BottomNavigationBarThemeCanBeUsedToHideAllLabels()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/66738.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomNavigationBarTheme: new BottomNavigationBarThemeData(
                ShowSelectedLabels: false,
                ShowUnselectedLabels: false)),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        Finder findVisibility = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<Visibility>());

        Finds.NWidgets(findVisibility, 2);
        Assert.False(tester.Widget<Visibility>(findVisibility.At(0)).Visible);
        Assert.False(tester.Widget<Visibility>(findVisibility.At(1)).Visible);
    }

    [Fact(DisplayName = "BottomNavigationBarTheme can be used to hide selected labels")]
    public void BottomNavigationBarThemeCanBeUsedToHideSelectedLabels()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/66738.
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomNavigationBarTheme: new BottomNavigationBarThemeData(
                ShowSelectedLabels: false,
                ShowUnselectedLabels: true)),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        Finder findFadeTransition = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<FadeTransition>());

        Finds.NWidgets(findFadeTransition, 2);
        Assert.Equal(0.0, tester.Widget<FadeTransition>(findFadeTransition.At(0)).Opacity.Value);
        Assert.Equal(1.0, tester.Widget<FadeTransition>(findFadeTransition.At(1)).Opacity.Value);
    }

    [Fact(DisplayName = "BottomNavigationBarTheme can be used to hide unselected labels")]
    public void BottomNavigationBarThemeCanBeUsedToHideUnselectedLabels()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(bottomNavigationBarTheme: new BottomNavigationBarThemeData(
                ShowSelectedLabels: true,
                ShowUnselectedLabels: false)),
            home: new Scaffold(bottomNavigationBar: new BottomNavigationBar(items: [
                new BottomNavigationBarItem(icon: new Icon(Icons.AcUnit), label: "AC"),
                new BottomNavigationBarItem(icon: new Icon(Icons.AccessAlarm), label: "Alarm")
            ]))));

        Finder findFadeTransition = Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<FadeTransition>());

        Finds.NWidgets(findFadeTransition, 2);
        Assert.Equal(1.0, tester.Widget<FadeTransition>(findFadeTransition.At(0)).Opacity.Value);
        Assert.Equal(0.0, tester.Widget<FadeTransition>(findFadeTransition.At(1)).Opacity.Value);
    }

    private static TextStyle IconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style!;
    }

    private static Material.Material Material(FrameworkDartTester tester)
    {
        return tester.FirstWidget<Material.Material>(Find.Descendant(
            of: Find.ByType<BottomNavigationBar>(),
            matching: Find.ByType<Material.Material>()));
    }
}
