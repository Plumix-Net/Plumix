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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_1_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class Semantics1UpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Semantics 1")]
    public void Semantics1()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        // smoketest
        tester.PumpWidget(new Semantics(
            container: true,
            child: new Semantics(
                label: "test1",
                textDirection: TextDirection.Ltr,
                selected: true,
                child: new Container())));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    label: "test1",
                    rect: TestSemantics.FullScreen,
                    flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected),
            ]));

        // control for forking
        tester.PumpWidget(new Semantics(
            container: true,
            child: new Column(
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                children:
                [
                    new SizedBox(
                        height: 10.0,
                        child: new Semantics(label: "child1", textDirection: TextDirection.Ltr, selected: true)),
                    new SizedBox(
                        height: 10.0,
                        child: new ExcludeSemantics(child: new Semantics(
                            label: "child1",
                            textDirection: TextDirection.Ltr,
                            selected: true))),
                ])));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    label: "child1",
                    rect: TestSemantics.FullScreen,
                    flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected),
            ]));

        // forking semantics
        tester.PumpWidget(new Semantics(
            container: true,
            child: new Column(
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                children:
                [
                    new SizedBox(
                        height: 10.0,
                        child: new Semantics(label: "child1", textDirection: TextDirection.Ltr, selected: true)),
                    new SizedBox(
                        height: 10.0,
                        child: new ExcludeSemantics(
                            excluding: false,
                            child: new Semantics(label: "child2", textDirection: TextDirection.Ltr, selected: true))),
                ])));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        rect: TestSemantics.FullScreen,
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                label: "child1",
                                rect: Rect.FromLTRB(0.0, 0.0, 800.0, 10.0),
                                flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected),
                            new TestSemantics(
                                id: 3,
                                label: "child2",
                                rect: Rect.FromLTRB(0.0, 0.0, 800.0, 10.0),
                                flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected),
                        ]),
                ]),
            ignoreTransform: true);

        // toggle a branch off
        tester.PumpWidget(new Semantics(
            container: true,
            child: new Column(
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                children:
                [
                    new SizedBox(
                        height: 10.0,
                        child: new Semantics(label: "child1", textDirection: TextDirection.Ltr, selected: true)),
                    new SizedBox(
                        height: 10.0,
                        child: new ExcludeSemantics(child: new Semantics(
                            label: "child2",
                            textDirection: TextDirection.Ltr,
                            selected: true))),
                ])));

        semantics.ExpectHasSemantics(TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    label: "child1",
                    rect: TestSemantics.FullScreen,
                    flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected),
            ]));

        // toggle a branch back on
        tester.PumpWidget(new Semantics(
            container: true,
            child: new Column(
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                children:
                [
                    new SizedBox(
                        height: 10.0,
                        child: new Semantics(label: "child1", textDirection: TextDirection.Ltr, selected: true)),
                    new SizedBox(
                        height: 10.0,
                        child: new ExcludeSemantics(
                            excluding: false,
                            child: new Semantics(label: "child2", textDirection: TextDirection.Ltr, selected: true))),
                ])));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        rect: TestSemantics.FullScreen,
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                label: "child1",
                                rect: Rect.FromLTRB(0.0, 0.0, 800.0, 10.0),
                                flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected),
                            new TestSemantics(
                                id: 3,
                                label: "child2",
                                rect: Rect.FromLTRB(0.0, 0.0, 800.0, 10.0),
                                flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected),
                        ]),
                ]),
            ignoreTransform: true);

        semantics.Dispose();
    }
}
