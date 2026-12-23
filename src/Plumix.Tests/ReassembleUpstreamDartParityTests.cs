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

// Dart parity source: flutter/packages/flutter/test/widgets/reassemble_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ReassembleUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "reassemble does not crash")]
    public void ReassembleDoesNotCrash()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Text("Hello World")));
        tester.Pump();
        BindingBase.ReassembleApplication();
        tester.Pump();
    }
}
