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

// Dart parity source: flutter/packages/flutter/test/widgets/implicit_semantics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ImplicitSemanticsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Implicit Semantics merge behavior")]
    public void ImplicitSemanticsMergeBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                container: true,
                child: new Column(children: [new Text("Michael Goderbauer"), new Text("goderbauer@google.com")]))));

        // SemanticsNode#0()
        //  └SemanticsNode#1(label: "Michael Goderbauer\ngoderbauer@google.com", textDirection: ltr)
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children: [TestSemantics.RootChild(id: 1, label: "Michael Goderbauer\n" + "goderbauer@google.com")]),
            ignoreRect: true,
            ignoreTransform: true);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                container: true,
                explicitChildNodes: true,
                child: new Column(children: [new Text("Michael Goderbauer"), new Text("goderbauer@google.com")]))));

        // SemanticsNode#0()
        //  └SemanticsNode#1()
        //    ├SemanticsNode#2(label: "Michael Goderbauer", textDirection: ltr)
        //    └SemanticsNode#3(label: "goderbauer@google.com", textDirection: ltr)
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        children:
                        [
                            new TestSemantics(id: 2, label: "Michael Goderbauer"),
                            new TestSemantics(id: 3, label: "goderbauer@google.com"),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                container: true,
                explicitChildNodes: true,
                child: new Semantics(
                    label: "Signed in as",
                    child: new Column(
                        children: [new Text("Michael Goderbauer"), new Text("goderbauer@google.com")])))));

        // SemanticsNode#0()
        //  └SemanticsNode#1()
        //    └SemanticsNode#4(label: "Signed in as\nMichael Goderbauer\ngoderbauer@google.com", textDirection: ltr)
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        children:
                        [
                            new TestSemantics(
                                id: 4,
                                label: "Signed in as\n" + "Michael Goderbauer\n" + "goderbauer@google.com"),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                container: true,
                child: new Semantics(
                    label: "Signed in as",
                    child: new Column(
                        children: [new Text("Michael Goderbauer"), new Text("goderbauer@google.com")])))));

        // SemanticsNode#0()
        //  └SemanticsNode#1(label: "Signed in as\nMichael Goderbauer\ngoderbauer@google.com", textDirection: ltr)
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        label: "Signed in as\n" + "Michael Goderbauer\n" + "goderbauer@google.com"),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Do not merge with conflicts")]
    public void DoNotMergeWithConflicts()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                container: true,
                child: new Column(
                    children:
                    [
                        new Semantics(label: "node 1", selected: true, child: new SizedBox(width: 10.0, height: 10.0)),
                        new Semantics(label: "node 2", selected: true, child: new SizedBox(width: 10.0, height: 10.0)),
                        new Semantics(label: "node 3", selected: true, child: new SizedBox(width: 10.0, height: 10.0)),
                    ]))));

        // SemanticsNode#0()
        //  └SemanticsNode#1()
        //   ├SemanticsNode#2(selected, label: "node 1", textDirection: ltr)
        //   ├SemanticsNode#3(selected, label: "node 2", textDirection: ltr)
        //   └SemanticsNode#4(selected, label: "node 3", textDirection: ltr)
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 1,
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected,
                                label: "node 1"),
                            new TestSemantics(
                                id: 3,
                                flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected,
                                label: "node 2"),
                            new TestSemantics(
                                id: 4,
                                flags: SemanticsFlags.HasSelectedState | SemanticsFlags.IsSelected,
                                label: "node 3"),
                        ]),
                ]),
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }
}
