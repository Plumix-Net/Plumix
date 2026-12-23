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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_11_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class Semantics11UpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "markNeedsSemanticsUpdate() called on non-boundary with non-boundary parent")]
    public void MarkNeedsSemanticsUpdateCalledOnNonBoundaryWithNonBoundaryParent()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Semantics(
            container: true,
            onTap: DummyTapHandler,
            child: new Semantics(
                onTap: DummyTapHandler,
                child: new Semantics(onTap: DummyTapHandler, textDirection: TextDirection.Ltr, label: "foo"))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        actions: SemanticsActions.Tap,
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                actions: SemanticsActions.Tap,
                                children: [new TestSemantics(id: 3, actions: SemanticsActions.Tap, label: "foo")]),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        // make a change causing call to markNeedsSemanticsUpdate()
        // This should not throw an assert.
        tester.PumpWidget(new Semantics(
            container: true,
            onTap: DummyTapHandler,
            child: new Semantics(
                onTap: DummyTapHandler,
                child: new Semantics(onTap: DummyTapHandler, textDirection: TextDirection.Ltr, label: "bar"))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        actions: SemanticsActions.Tap,
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                actions: SemanticsActions.Tap,
                                children: [new TestSemantics(id: 3, actions: SemanticsActions.Tap, label: "bar")]),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    private static void DummyTapHandler()
    {
    }
}
