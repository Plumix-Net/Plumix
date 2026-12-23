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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_3_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class Semantics3UpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Semantics 3")]
    public void Semantics3()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        // implicit annotators
        tester.PumpWidget(new Semantics(
            container: true,
            child: new Semantics(
                label: "test",
                textDirection: TextDirection.Ltr,
                child: new Semantics(@checked: true))));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                    label: "test",
                    rect: TestSemantics.FullScreen),
            ]));

        // remove one
        tester.PumpWidget(new Semantics(container: true, child: new Semantics(@checked: true)));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                    rect: TestSemantics.FullScreen),
            ]));

        // change what it says
        tester.PumpWidget(new Semantics(
            container: true,
            child: new Semantics(label: "test", textDirection: TextDirection.Ltr)));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    label: "test",
                    textDirection: TextDirection.Ltr,
                    rect: TestSemantics.FullScreen),
            ]));

        // add a node
        tester.PumpWidget(new Semantics(
            container: true,
            child: new Semantics(
                @checked: true,
                child: new Semantics(label: "test", textDirection: TextDirection.Ltr))));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    flags: SemanticsFlags.HasCheckedState | SemanticsFlags.IsChecked,
                    label: "test",
                    rect: TestSemantics.FullScreen),
            ]));

        int changeCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => changeCount += 1);

        // make no changes
        tester.PumpWidget(new Semantics(
            container: true,
            child: new Semantics(
                @checked: true,
                child: new Semantics(label: "test", textDirection: TextDirection.Ltr))));

        Assert.Equal(0, changeCount);

        semantics.Dispose();
    }
}
