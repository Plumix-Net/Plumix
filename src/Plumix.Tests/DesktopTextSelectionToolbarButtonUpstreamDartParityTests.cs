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

// Dart parity source: material_ui/test/desktop_text_selection_toolbar_button_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class DesktopTextSelectionToolbarButtonUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "DesktopTextSelectionToolbarButton does not crash at zero area")]
    public void DesktopTextSelectionToolbarButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(
            child: new DesktopTextSelectionToolbarButton(
            onPressed: null,
            child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DesktopTextSelectionToolbarButton>()));
    }

    [Fact(DisplayName = "DesktopTextSelectionToolbarButton keeps Material 3 TextButton defaults when text buttons use "
        + "Material 3 Expressive")]
    public void DesktopTextSelectionToolbarButtonKeepsMaterial3TextButtonDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        (Size Size, Color? Color) MeasureButton(bool expressive)
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(
                    platform: TargetPlatform.MacOS,
                    textButtonTheme: new TextButtonThemeData(
                        variant: expressive ? StyleVariant.Material3Expressive : null)),
                home: new Scaffold(body: new Center(
                    child: new DesktopTextSelectionToolbarButton(onPressed: null, child: new Text("Paste"))))));
            // Let the theme change animation finish.
            tester.PumpAndSettle();
            Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<DesktopTextSelectionToolbarButton>(),
                matching: Find.ByType<Material.Material>()));
            return (tester.GetSize(Find.ByType<DesktopTextSelectionToolbarButton>()), material.Color);
        }

        (Size Size, Color? Color) material3 = MeasureButton(expressive: false);
        Assert.True(material3.Size.Height < 48.0);
        Assert.Equal(MaterialColors.Transparent, material3.Color);
        Assert.Equal(material3, MeasureButton(expressive: true));
    }
}
