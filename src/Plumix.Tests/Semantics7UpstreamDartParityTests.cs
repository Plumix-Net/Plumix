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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_7_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class Semantics7UpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Semantics 7 - Merging")]
    public void Semantics7Merging()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        string label = null!;

        label = "1";
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                fit: StackFit.Expand,
                children:
                [
                    new MergeSemantics(child: new Semantics(
                        @checked: true,
                        container: true,
                        child: new Semantics(container: true, label: label))),
                    new MergeSemantics(child: new Stack(
                        fit: StackFit.Expand,
                        children: [new Semantics(@checked: true), new Semantics(label: label)])),
                ])));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                    label: label,
                    rect: TestSemantics.FullScreen),
                TestSemantics.RootChild(
                    id: 4,
                    flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                    label: label,
                    rect: TestSemantics.FullScreen),
            ]));

        label = "2";
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                fit: StackFit.Expand,
                children:
                [
                    new MergeSemantics(child: new Semantics(
                        @checked: true,
                        container: true,
                        child: new Semantics(container: true, label: label))),
                    new MergeSemantics(child: new Stack(
                        fit: StackFit.Expand,
                        children: [new Semantics(@checked: true), new Semantics(label: label)])),
                ])));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                    label: label,
                    rect: TestSemantics.FullScreen),
                TestSemantics.RootChild(
                    id: 4,
                    flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                    label: label,
                    rect: TestSemantics.FullScreen),
            ]));

        semantics.Dispose();
    }
}
