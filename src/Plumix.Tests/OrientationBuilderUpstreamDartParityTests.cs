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

// Dart parity source: flutter/packages/flutter/test/widgets/orientation_builder_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OrientationBuilderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "OrientationBuilder OrientationBuilder reports landscape when width > height")]
    public void OrientationBuilderReportsLandscapeWhenWidthHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        Orientation? orientation = null;

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(Size: new Size(600.0, 800.0)),
            child: new Center(child: new SizedBox(
                width: 200.0,
                height: 100.0,
                child: new OrientationBuilder(builder: (context, o) =>
                {
                    orientation = o;
                    return new Container();
                })))));

        // OrientationBuilder should report landscape because width (200) > height (100).
        Assert.Equal(Orientation.Landscape, orientation);
    }
}
