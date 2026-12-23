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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_6_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class Semantics6UpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "can change semantics in a branch blocked by BlockSemantics")]
    public void CanChangeSemanticsInABranchBlockedByBlockSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    label: "hello",
                    textDirection: TextDirection.Ltr,
                    rect: TestSemantics.FullScreen),
            ]);

        tester.PumpWidget(BuildWidget(blockedText: "one"));

        semantics.ExpectHasSemantics(expectedSemantics);

        // The purpose of the test is to ensure that this change does not throw.
        tester.PumpWidget(BuildWidget(blockedText: "two"));

        semantics.ExpectHasSemantics(expectedSemantics);

        // Ensure that the previously blocked semantics end up in the tree correctly when unblocked.
        tester.PumpWidget(BuildWidget(blockedText: "two", blocking: false));
        semantics.ExpectIncludesNodeWith(label: "two", textDirection: TextDirection.Ltr);

        semantics.Dispose();
    }

    private static Widget BuildWidget(string blockedText, bool blocking = true)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                fit: StackFit.Expand,
                children:
                [
                    new Semantics(container: true, child: new ListView(children: [new Text(blockedText)])),
                    new BlockSemantics(blocking: blocking, child: new Semantics(label: "hello", container: true)),
                ]));
    }
}
