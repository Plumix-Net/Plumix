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

// Dart parity source: flutter/packages/flutter/test/gestures/transformed_scale_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TransformedScaleUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "gets local coordinates")]
    public void GetsLocalCoordinates()
    {
        using FrameworkDartTester tester = CreateTester();
        List<ScaleStartDetails> startDetails = [];
        List<ScaleUpdateDetails> updateDetails = [];

        Key redContainer = new UniqueKey();
        tester.PumpWidget(new Center(child: new GestureDetector(
            onScaleStart: details => startDetails.Add(details),
            onScaleUpdate: details => updateDetails.Add(details),
            child: new Container(key: redContainer, width: 100.0, height: 100.0, color: new Color(0xFFFF0000)))));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)) - new Offset(20.0, 20.0),
            kind: PointerDeviceKind.Touch);
        TestGesture pointer2 = tester.StartGesture(
            tester.GetCenter(Find.ByKey(redContainer)) + new Offset(30.0, 30.0),
            kind: PointerDeviceKind.Touch);
        pointer2.MoveTo(tester.GetCenter(Find.ByKey(redContainer)) + new Offset(20.0, 20.0));

        Assert.Equal(new Offset(50.0, 50.0), updateDetails.Single().LocalFocalPoint);
        Assert.Equal(new Offset(400.0, 300.0), updateDetails.Single().FocalPoint);

        Assert.Equal(2, startDetails.Count);
        Assert.Equal(new Offset(30.0, 30.0), startDetails[0].LocalFocalPoint);
        Assert.Equal(new Offset(380.0, 280.0), startDetails[0].FocalPoint);
        Assert.Equal(new Offset(50.0, 50.0), startDetails[^1].LocalFocalPoint);
        Assert.Equal(new Offset(400.0, 300.0), startDetails[^1].FocalPoint);

        tester.PumpAndSettle();
        gesture.Up();
        pointer2.Up();
        tester.PumpAndSettle();
    }
}
