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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_4_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class Semantics4UpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Semantics 4")]
    public void Semantics4()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        //    O
        //   / \       O=root
        //  L   L      L=node with label
        //     / \     C=node with checked
        //    C   C*   *=node removed next pass
        //
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                fit: StackFit.Expand,
                children:
                [
                    new Semantics(container: true, label: "L1"),
                    new Semantics(
                        label: "L2",
                        container: true,
                        child: new Stack(
                            fit: StackFit.Expand,
                            children: [new Semantics(@checked: true), new Semantics(@checked: false)])),
                ])));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(id: 1, label: "L1", rect: TestSemantics.FullScreen),
                TestSemantics.RootChild(
                    id: 2,
                    label: "L2",
                    rect: TestSemantics.FullScreen,
                    children:
                    [
                        new TestSemantics(
                            id: 3,
                            flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                            rect: TestSemantics.FullScreen),
                        new TestSemantics(id: 4, flags: SemanticsFlags.HasCheckedState, rect: TestSemantics.FullScreen),
                    ]),
            ]));

        //    O        O=root
        //   / \       L=node with label
        //  L* LC      C=node with checked
        //             *=node removed next pass
        //
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                fit: StackFit.Expand,
                children:
                [
                    new Semantics(label: "L1", container: true),
                    new Semantics(
                        label: "L2",
                        container: true,
                        child: new Stack(
                            fit: StackFit.Expand,
                            children: [new Semantics(@checked: true), new Semantics()])),
                ])));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(id: 1, label: "L1", rect: TestSemantics.FullScreen),
                TestSemantics.RootChild(
                    id: 2,
                    label: "L2",
                    flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                    rect: TestSemantics.FullScreen),
            ]));

        //             O=root
        //    OLC      L=node with label
        //             C=node with checked
        //
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                fit: StackFit.Expand,
                children:
                [
                    new Semantics(),
                    new Semantics(
                        label: "L2",
                        container: true,
                        child: new Stack(
                            fit: StackFit.Expand,
                            children: [new Semantics(@checked: true), new Semantics()])),
                ])));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 2,
                    label: "L2",
                    flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                    rect: TestSemantics.FullScreen),
            ]));

        semantics.Dispose();
    }
}
