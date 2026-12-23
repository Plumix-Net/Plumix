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

// Dart parity source: flutter/packages/flutter/test/widgets/physical_model_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PhysicalModelUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Color DebugCanvas = new Color(0xFFFAFAFA);

    private static readonly Color DebugText = new Color(0xDD000000);

    [DebugOnlyFact(DisplayName = "PhysicalModel - clips when overflows and elevation is 0")]
    public void PhysicalModelClipsWhenOverflowsAndElevationIs0()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        tester.PumpWidget(new MediaQuery(
            key: key,
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new DefaultTextStyle(
                    style: new TextStyle(Color: DebugText, FontFamily: "Roboto"),
                    child: new Padding(
                        insets: EdgeInsets.All(50.0),
                        child: new Row(
                            children:
                            [
                                new PhysicalModel(
                                    color: DebugCanvas,
                                    child: new Text("A long long long long long long long string")),
                                new PhysicalModel(
                                    color: DebugCanvas,
                                    child: new Text("A long long long long long long long string")),
                                new PhysicalModel(
                                    color: DebugCanvas,
                                    child: new Text("A long long long long long long long string")),
                                new PhysicalModel(
                                    color: DebugCanvas,
                                    child: new Text("A long long long long long long long string")),
                            ]))))));

        var exception = (FlutterError)tester.TakeException()!;
        Assert.IsAssignableFrom<FlutterError>(exception);
        // ignore: avoid_dynamic_calls
        Assert.Equal(DiagnosticLevel.Summary, exception.Diagnostics[0].Level);
        // ignore: avoid_dynamic_calls
        Assert.StartsWith("A RenderFlex overflowed by ", exception.Diagnostics[0].ToString());
    }
}
