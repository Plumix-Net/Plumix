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

// Dart parity source: flutter/packages/flutter/test/painting/rounded_superellipse_border_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RoundedSuperellipseBorderUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Widget ContainerWithBorder(Size size, BorderRadiusGeometry radius)
    {
        return new Center(child: new Container(
            height: size.Height,
            width: size.Width,
            decoration: new ShapeDecoration(
                Color: Color.FromARGB(255, 120, 120, 120),
                Shape: new RoundedSuperellipseBorder(
                    side: new BorderSide(color: Color.FromARGB(255, 255, 0, 0), width: 4.0),
                    borderRadius: radius))));
    }
}
