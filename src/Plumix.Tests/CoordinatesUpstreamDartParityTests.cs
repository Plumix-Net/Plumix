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

// Dart parity source: flutter/packages/flutter/test/widgets/coordinates_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CoordinatesUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Comparing coordinates")]
    public void ComparingCoordinates()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyA = new LabeledGlobalKey<State>(null);
        Key keyB = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new Positioned(top: 100.0, left: 100.0, child: new SizedBox(key: keyA, width: 10.0, height: 10.0)),
                new Positioned(left: 100.0, top: 200.0, child: new SizedBox(key: keyB, width: 20.0, height: 10.0)),
            ]));

        RenderBox boxA = tester.RenderObject<RenderBox>(Find.ByKey(keyA));
        Assert.Equal(new Offset(100.0, 100.0), boxA.LocalToGlobal(Offset.Zero));

        RenderBox boxB = tester.RenderObject<RenderBox>(Find.ByKey(keyB));
        Assert.Equal(new Offset(100.0, 200.0), boxB.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Offset(10.0, 5.0), boxB.GlobalToLocal(new Offset(110.0, 205.0)));
    }
}
