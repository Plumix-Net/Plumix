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

// Dart parity source: material_ui/test/menu_button_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class MenuButtonThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "MenuButtonThemeData lerp special cases")]
    public void MenuButtonThemeDataLerpSpecialCases()
    {
        Assert.Null(MenuButtonThemeData.Lerp(null, null, 0));
        var data = new MenuButtonThemeData();
        Assert.True(ReferenceEquals(MenuButtonThemeData.Lerp(data, data, 0.5), data));
    }
}
