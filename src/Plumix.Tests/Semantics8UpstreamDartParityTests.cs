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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_8_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class Semantics8UpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Semantics 8 - Merging with reset")]
    public void Semantics8MergingWithReset()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MergeSemantics(child: new Semantics(
            container: true,
            child: new Semantics(
                container: true,
                child: new Stack(
                    textDirection: TextDirection.Ltr,
                    children:
                    [
                        new Semantics(@checked: true),
                        new Semantics(label: "label", textDirection: TextDirection.Ltr),
                    ])))));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                    label: "label",
                    textDirection: TextDirection.Ltr,
                    rect: TestSemantics.FullScreen),
            ]));

        // switch the order of the inner Semantics node to trigger a reset
        tester.PumpWidget(new MergeSemantics(child: new Semantics(
            container: true,
            child: new Semantics(
                container: true,
                child: new Stack(
                    textDirection: TextDirection.Ltr,
                    children:
                    [
                        new Semantics(label: "label", textDirection: TextDirection.Ltr),
                        new Semantics(@checked: true),
                    ])))));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                    label: "label",
                    textDirection: TextDirection.Ltr,
                    rect: TestSemantics.FullScreen),
            ]));

        semantics.Dispose();
    }
}
