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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_5_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class Semantics5UpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Semantics 5")]
    public void Semantics5()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            fit: StackFit.Expand,
            children:
            [
                new Semantics(),
                new Semantics(container: true),
                new Semantics(label: "label", textDirection: TextDirection.Ltr),
            ]));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(id: 1, rect: TestSemantics.FullScreen),
                TestSemantics.RootChild(id: 2, label: "label", rect: TestSemantics.FullScreen),
            ]));

        semantics.Dispose();
    }
}
