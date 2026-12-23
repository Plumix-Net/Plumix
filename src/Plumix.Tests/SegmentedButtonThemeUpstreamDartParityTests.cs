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

// Dart parity source: material_ui/test/segmented_button_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SegmentedButtonThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static RenderObject GetOverlayColor(FrameworkDartTester tester)
    {
        return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
    }

    [Fact(DisplayName = "SegmentedButtonThemeData copyWith, ==, hashCode basics")]
    public void SegmentedButtonThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new SegmentedButtonThemeData().CopyWith(), new SegmentedButtonThemeData());
        Assert.Equal(
            new SegmentedButtonThemeData().CopyWith().GetHashCode(),
            new SegmentedButtonThemeData().GetHashCode());

        var custom = new SegmentedButtonThemeData(
            Style: new ButtonStyle(BackgroundColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Green)),
            SelectedIcon: new Icon(Icons.Error));
        SegmentedButtonThemeData copy = new SegmentedButtonThemeData().CopyWith(
            style: custom.Style,
            selectedIcon: custom.SelectedIcon);
        Assert.Equal(custom, copy);
    }

    [Fact(DisplayName = "SegmentedButtonThemeData lerp special cases")]
    public void SegmentedButtonThemeDataLerpSpecialCases()
    {
        Assert.Equal(new SegmentedButtonThemeData(), SegmentedButtonThemeData.Lerp(null, null, 0));
        var theme = new SegmentedButtonThemeData();
        Assert.True(ReferenceEquals(SegmentedButtonThemeData.Lerp(theme, theme, 0.5), theme));
    }

    [DebugOnlyFact(DisplayName = "Default SegmentedButtonThemeData debugFillProperties")]
    public void DefaultSegmentedButtonThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new SegmentedButtonThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(new List<string>(), description);
    }

    [Fact(DisplayName = "With no other configuration, defaults are used")]
    public void WithNoOtherConfigurationDefaultsAreUsed()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new SegmentedButton<int>(
                segments: [
                    new ButtonSegment<int>(value: 1, label: new Text("1")),
                    new ButtonSegment<int>(value: 2, label: new Text("2")),
                    new ButtonSegment<int>(value: 3, label: new Text("3"), enabled: false)
                ],
                selected: new HashSet<int> { 2 },
                onSelectionChanged: _ => { })))));

        // Test first segment, should be enabled
        {
            Finder text = Find.Text("1");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.Check));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(MaterialColors.Transparent, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(theme.ColorScheme.OnSurface, material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.Nothing(selectedIcon);
        }

        // Test second segment, should be enabled and selected
        {
            Finder text = Find.Text("2");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.Check));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(theme.ColorScheme.SecondaryContainer, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(theme.ColorScheme.OnSecondaryContainer, material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.OneWidget(selectedIcon);
        }

        // Test last segment, should be disabled
        {
            Finder text = Find.Text("3");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.Check));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(MaterialColors.Transparent, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(theme.ColorScheme.OnSurface.WithOpacity(0.38), material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.Nothing(selectedIcon);
        }
    }

    [Fact(DisplayName = "ThemeData.segmentedButtonTheme overrides defaults")]
    public void ThemeDataSegmentedButtonThemeOverridesDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(segmentedButtonTheme: new SegmentedButtonThemeData(
            Style: new ButtonStyle(
                BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return MaterialColors.Blue;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return MaterialColors.Purple;
                    }
                    return null;
                }),
                ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return MaterialColors.Yellow;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return MaterialColors.Brown;
                    }
                    else
                    {
                        return MaterialColors.Cyan;
                    }
                })),
            SelectedIcon: new Icon(Icons.Error)));
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new SegmentedButton<int>(
                segments: [
                    new ButtonSegment<int>(value: 1, label: new Text("1")),
                    new ButtonSegment<int>(value: 2, label: new Text("2")),
                    new ButtonSegment<int>(value: 3, label: new Text("3"), enabled: false)
                ],
                selected: new HashSet<int> { 2 },
                onSelectionChanged: _ => { })))));

        // Test first segment, should be enabled
        {
            Finder text = Find.Text("1");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.Error));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(MaterialColors.Transparent, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(MaterialColors.Cyan, material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.Nothing(selectedIcon);
        }

        // Test second segment, should be enabled and selected
        {
            Finder text = Find.Text("2");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.Error));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(MaterialColors.Purple, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(MaterialColors.Brown, material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.OneWidget(selectedIcon);
        }

        // Test last segment, should be disabled
        {
            Finder text = Find.Text("3");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.Error));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(MaterialColors.Blue, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(MaterialColors.Yellow, material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.Nothing(selectedIcon);
        }
    }

    [Fact(DisplayName = "SegmentedButtonTheme overrides ThemeData and defaults")]
    public void SegmentedButtonThemeOverridesThemeDataAndDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var global = new SegmentedButtonThemeData(
            Style: new ButtonStyle(
                BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return MaterialColors.Blue;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return MaterialColors.Purple;
                    }
                    return null;
                }),
                ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return MaterialColors.Yellow;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return MaterialColors.Brown;
                    }
                    else
                    {
                        return MaterialColors.Cyan;
                    }
                })),
            SelectedIcon: new Icon(Icons.Error));
        var segmentedTheme = new SegmentedButtonThemeData(
            Style: new ButtonStyle(
                BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return MaterialColors.LightBlue;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return MaterialColors.LightGreen;
                    }
                    return null;
                }),
                ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return MaterialColors.Lime;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return MaterialColors.Amber;
                    }
                    else
                    {
                        return MaterialColors.DeepPurple;
                    }
                })),
            SelectedIcon: new Icon(Icons.PlusOne));
        var theme = new ThemeData(segmentedButtonTheme: global);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new SegmentedButtonTheme(
                data: segmentedTheme,
                child: new Scaffold(body: new Center(child: new SegmentedButton<int>(
                    segments: [
                        new ButtonSegment<int>(value: 1, label: new Text("1")),
                        new ButtonSegment<int>(value: 2, label: new Text("2")),
                        new ButtonSegment<int>(value: 3, label: new Text("3"), enabled: false)
                    ],
                    selected: new HashSet<int> { 2 },
                    onSelectionChanged: _ => { }))))));

        // Test first segment, should be enabled
        {
            Finder text = Find.Text("1");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.PlusOne));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(Ms(200), material.AnimationDuration);
            Assert.Null(material.BorderRadius);
            Assert.Equal(MaterialColors.Transparent, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(MaterialColors.DeepPurple, material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.Nothing(selectedIcon);
        }

        // Test second segment, should be enabled and selected
        {
            Finder text = Find.Text("2");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.PlusOne));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(Ms(200), material.AnimationDuration);
            Assert.Null(material.BorderRadius);
            Assert.Equal(MaterialColors.LightGreen, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(MaterialColors.Amber, material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.OneWidget(selectedIcon);
        }

        // Test last segment, should be disabled
        {
            Finder text = Find.Text("3");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.PlusOne));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(Ms(200), material.AnimationDuration);
            Assert.Null(material.BorderRadius);
            Assert.Equal(MaterialColors.LightBlue, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(MaterialColors.Lime, material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.Nothing(selectedIcon);
        }
    }

    [Fact(DisplayName = "Widget parameters overrides SegmentedTheme, ThemeData and defaults")]
    public void WidgetParametersOverridesSegmentedThemeThemeDataAndDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var global = new SegmentedButtonThemeData(
            Style: new ButtonStyle(
                BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return MaterialColors.Blue;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return MaterialColors.Purple;
                    }
                    return null;
                }),
                ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return MaterialColors.Yellow;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return MaterialColors.Brown;
                    }
                    else
                    {
                        return MaterialColors.Cyan;
                    }
                })),
            SelectedIcon: new Icon(Icons.Error));
        var segmentedTheme = new SegmentedButtonThemeData(
            Style: new ButtonStyle(
                BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return MaterialColors.LightBlue;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return MaterialColors.LightGreen;
                    }
                    return null;
                }),
                ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    if (states.Contains(WidgetState.Disabled))
                    {
                        return MaterialColors.Lime;
                    }
                    if (states.Contains(WidgetState.Selected))
                    {
                        return MaterialColors.Amber;
                    }
                    else
                    {
                        return MaterialColors.DeepPurple;
                    }
                })),
            SelectedIcon: new Icon(Icons.PlusOne));
        var theme = new ThemeData(segmentedButtonTheme: global);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new SegmentedButtonTheme(
                data: segmentedTheme,
                child: new Scaffold(body: new Center(child: new SegmentedButton<int>(
                    segments: [
                        new ButtonSegment<int>(value: 1, label: new Text("1")),
                        new ButtonSegment<int>(value: 2, label: new Text("2")),
                        new ButtonSegment<int>(value: 3, label: new Text("3"), enabled: false)
                    ],
                    selected: new HashSet<int> { 2 },
                    onSelectionChanged: _ => { },
                    style: new ButtonStyle(
                        BackgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                        {
                            if (states.Contains(WidgetState.Disabled))
                            {
                                return MaterialColors.Black12;
                            }
                            if (states.Contains(WidgetState.Selected))
                            {
                                return MaterialColors.Grey;
                            }
                            return null;
                        }),
                        ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                        {
                            if (states.Contains(WidgetState.Disabled))
                            {
                                return MaterialColors.AmberAccent;
                            }
                            if (states.Contains(WidgetState.Selected))
                            {
                                return MaterialColors.DeepOrange;
                            }
                            else
                            {
                                return MaterialColors.DeepPurpleAccent;
                            }
                        })),
                    selectedIcon: new Icon(Icons.Alarm)))))));

        // Test first segment, should be enabled
        {
            Finder text = Find.Text("1");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.Alarm));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(Ms(200), material.AnimationDuration);
            Assert.Null(material.BorderRadius);
            Assert.Equal(MaterialColors.Transparent, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(MaterialColors.DeepPurpleAccent, material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.Nothing(selectedIcon);
        }

        // Test second segment, should be enabled and selected
        {
            Finder text = Find.Text("2");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.Alarm));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(Ms(200), material.AnimationDuration);
            Assert.Null(material.BorderRadius);
            Assert.Equal(MaterialColors.Grey, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(MaterialColors.DeepOrange, material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.OneWidget(selectedIcon);
        }

        // Test last segment, should be disabled
        {
            Finder text = Find.Text("3");
            Finder parent = Find.Ancestor(of: text, matching: Find.ByType<Material.Material>()).First;
            Finder selectedIcon = Find.Descendant(of: parent, matching: Find.ByIcon(Icons.Alarm));
            Material.Material material = tester.Widget<Material.Material>(parent);
            Assert.Equal(Ms(200), material.AnimationDuration);
            Assert.Null(material.BorderRadius);
            Assert.Equal(MaterialColors.Black12, material.Color);
            Assert.Equal(new RoundedRectangleBorder(), material.Shape);
            Assert.Equal(MaterialColors.AmberAccent, material.TextStyle!.Color);
            Assert.Equal("Roboto", material.TextStyle!.FontFamily);
            Assert.Equal(14.0, material.TextStyle!.FontSize);
            Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
            Finds.Nothing(selectedIcon);
        }
    }

    [Fact(DisplayName = "SegmentedButtonTheme SegmentedButton.styleFrom overlayColor overrides default overlay color")]
    public void SegmentedButtonThemeSegmentedButtonStyleFromOverlayColorOverridesDefaultOverlayColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var overlayColor = new Color(0xffff0000);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                segmentedButtonTheme: new SegmentedButtonThemeData(
                    Style: SegmentedButton<int>.StyleFrom(overlayColor: overlayColor))),
            home: new Scaffold(body: new Center(child: new SegmentedButton<int>(
                segments: [
                    new ButtonSegment<int>(value: 0, label: new Text("Option 1")),
                    new ButtonSegment<int>(value: 1, label: new Text("Option 2"))
                ],
                onSelectionChanged: _ => { },
                selected: new HashSet<int> { 1 })))));

        // Hovered selected segment,
        Offset center = tester.GetCenter(Find.Text("Option 1"));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor.WithOpacity(0.08)));

        // Hovered unselected segment,
        center = tester.GetCenter(Find.Text("Option 2"));
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor.WithOpacity(0.08)));

        // Highlighted unselected segment (pressed).
        center = tester.GetCenter(Find.Text("Option 1"));
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: overlayColor.WithOpacity(0.08))
                .Rect(color: overlayColor.WithOpacity(0.1)));
        // Remove pressed and hovered states,
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Highlighted selected segment (pressed)
        center = tester.GetCenter(Find.Text("Option 2"));
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: overlayColor.WithOpacity(0.08))
                .Rect(color: overlayColor.WithOpacity(0.1)));
        // Remove pressed and hovered states,
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused unselected segment.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor.WithOpacity(0.1)));

        // Focused selected segment.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor.WithOpacity(0.1)));
    }
}
