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

// Dart parity source: material_ui/test/colors_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ColorsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "MaterialColor swatch comparison")]
    public void MaterialColorSwatchComparison()
    {
        var sampleMap = new Dictionary<int, Color> { [50] = new Color(0xFFE1F5FE), [100] = new Color(0xFFB3E5FC) };
        var anotherMap = new Dictionary<int, Color> { [50] = new Color(0xFFE1F5FE), [100] = new Color(0xFFB3E5FC) };
        var first = new MaterialColor(0, sampleMap);
        var second = new MaterialColor(0, sampleMap);
        var third = new MaterialColor(0, anotherMap);
        Assert.Equal(second, first);
        Assert.Equal(third, first);
    }
}
