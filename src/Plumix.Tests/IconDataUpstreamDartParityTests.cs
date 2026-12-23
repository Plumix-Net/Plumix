using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/icon_data_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class IconDataUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "IconDataDiagnosticsProperty includes valueProperties in JSON")]
    public void IconDataDiagnosticsPropertyIncludesValuePropertiesInJSON()
    {
        var property = new IconDataProperty("foo", new IconData(101010));
        var valueProperties = (Dictionary<string, object>)property.ToJsonMap(
            new DefaultDiagnosticsSerializationDelegate()).GetValueOrDefault("valueProperties")!;
        Assert.Equal(101010, valueProperties.GetValueOrDefault("codePoint"));

        property = new IconDataProperty("foo", null);
        Dictionary<string, object?> json = property.ToJsonMap(new DefaultDiagnosticsSerializationDelegate());
        Assert.False(json.ContainsKey("valueProperties"));
    }
}
